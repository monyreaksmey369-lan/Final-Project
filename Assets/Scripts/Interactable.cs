using System.Collections.Generic;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    public string itemName = "Key A";
    [Tooltip("Match this ID to the door's Required Key ID. Key A = 1, Key B = 2, Key C = 3.")]
    public int keyID = 1;

    [Header("Pickup Behavior")]
    public bool destroyOnPickup = true;
    public bool autoAddColliderIfMissing = true;
    public AudioClip pickupSound;

    [Header("Hover & Spin")]
    public bool enableHoverAndSpin = false;
    public float hoverAmplitude = 0.05f;
    public float hoverSpeed = 2.0f;
    public float spinSpeed = 36f;

    [Header("Sparkle Bling (4-Point Stars + Streaks + Soft Halo)")]
    public bool enableBlingSparkle = false;
    public float sparkleIntensity = 0.55f;
    public float sparkleScaleMultiplier = 1.0f;
    public bool enableSoftLight = false;

    private struct BlingItem
    {
        public SpriteRenderer renderer;
        public Vector2 baseScale;
        public float baseAlpha;
        public float phase;
        public float speed;
        public int kind; // 0 = star, 1 = streak, 2 = halo
    }

    private Vector3 _basePos;
    private float _visualCenterLocalY = 0.88f;
    private float _constellationScale = 1.0f;
    private Transform _blingRoot;
    private Light _blingLight;
    private readonly List<BlingItem> _blingItems = new List<BlingItem>();

    private Texture2D _starTex;
    private Texture2D _streakTex;
    private Texture2D _haloTex;
    private Sprite _starSprite;
    private Sprite _streakSprite;
    private Sprite _haloSprite;
    private Material _blingMat;

    private void Awake()
    {
        enableHoverAndSpin = false;
        enableBlingSparkle = false;
        enableSoftLight = false;

        _basePos = transform.position;
        MeasureKeyBounds();

        if (autoAddColliderIfMissing && GetComponentInChildren<Collider>() == null)
        {
            BoxCollider col = gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, _visualCenterLocalY, 0f);
            col.size = new Vector3(0.8f * _constellationScale, 1.75f * _constellationScale, 0.4f * _constellationScale);
        }

        if (enableBlingSparkle)
            BuildSparkleConstellation();

        _blingLight = GetComponentInChildren<Light>(true);
        if (enableSoftLight && _blingLight == null)
        {
            GameObject lightObj = new GameObject("Key_Soft_Sheen_Light");
            lightObj.transform.SetParent(transform, false);
            lightObj.transform.localPosition = new Vector3(0f, _visualCenterLocalY + 0.35f * _constellationScale, 0.45f * _constellationScale);
            _blingLight = lightObj.AddComponent<Light>();
            _blingLight.type = LightType.Point;
            _blingLight.color = GetSoftTintForKeyID(keyID);
            _blingLight.range = 4.0f * _constellationScale;
            _blingLight.intensity = 1.05f;
            _blingLight.shadows = LightShadows.None;
        }
    }

    private void MeasureKeyBounds()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0) return;

        Bounds b = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            b.Encapsulate(renderers[i].bounds);

        Bounds localBounds = new Bounds();
        for (int i = 0; i < 8; i++)
        {
            Vector3 worldCorner = new Vector3(
                (i & 1) == 0 ? b.min.x : b.max.x,
                (i & 2) == 0 ? b.min.y : b.max.y,
                (i & 4) == 0 ? b.min.z : b.max.z);
            Vector3 localCorner = transform.InverseTransformPoint(worldCorner);

            if (i == 0)
                localBounds = new Bounds(localCorner, Vector3.zero);
            else
                localBounds.Encapsulate(localCorner);
        }

        if (localBounds.size.y > 0.05f)
        {
            _visualCenterLocalY = localBounds.center.y;
            _constellationScale = Mathf.Clamp(localBounds.size.y / 1.52f, 0.25f, 4.0f);
        }
    }

    private void Update()
    {
        float t = Time.time;
        float effectiveSparkleIntensity = GetEffectiveSparkleIntensity();

        if (enableHoverAndSpin)
        {
            float bob = Mathf.Sin(t * hoverSpeed) * hoverAmplitude;
            transform.position = new Vector3(_basePos.x, _basePos.y + bob, _basePos.z);
            transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
        }

        if (_blingLight != null)
        {
            _blingLight.enabled = enableSoftLight && enableBlingSparkle;
            if (_blingLight.enabled)
            {
                _blingLight.color = GetSoftTintForKeyID(keyID);
                _blingLight.intensity = (0.95f + Mathf.Sin(t * 3.0f) * 0.2f) * effectiveSparkleIntensity;
            }
        }
    }

    private void LateUpdate()
    {
        if (_blingRoot == null) return;

        _blingRoot.gameObject.SetActive(enableBlingSparkle);
        if (!enableBlingSparkle) return;

        float bobOffset = enableHoverAndSpin ? Mathf.Sin(Time.time * hoverSpeed) * hoverAmplitude * 0.15f : 0f;
        _blingRoot.position = transform.TransformPoint(new Vector3(0f, _visualCenterLocalY + bobOffset, 0f));

        Camera cam = Camera.main;
        if (cam != null)
            _blingRoot.rotation = cam.transform.rotation;

        float sMul = _constellationScale * Mathf.Max(0.1f, sparkleScaleMultiplier);
        _blingRoot.localScale = Vector3.one;

        float t = Time.time;
        float effectiveSparkleIntensity = GetEffectiveSparkleIntensity();
        for (int i = 0; i < _blingItems.Count; i++)
        {
            BlingItem item = _blingItems[i];
            if (item.renderer == null) continue;

            float wave = 0.5f + 0.5f * Mathf.Sin(t * item.speed + item.phase);
            if (item.kind == 0)
            {
                float twinkle = 0.62f + 0.52f * Mathf.Pow(wave, 2.4f);
                float alpha = Mathf.Clamp01(item.baseAlpha * (0.48f + 0.62f * Mathf.Pow(wave, 1.8f)) * effectiveSparkleIntensity);
                item.renderer.transform.localScale = new Vector3(item.baseScale.x * twinkle * sMul, item.baseScale.y * twinkle * sMul, 1f);
                item.renderer.color = new Color(1f, 1f, 1f, alpha);
            }
            else if (item.kind == 1)
            {
                float shimmer = 0.86f + 0.2f * Mathf.Sin(t * item.speed + item.phase);
                float alpha = Mathf.Clamp01(item.baseAlpha * (0.62f + 0.42f * wave) * effectiveSparkleIntensity);
                item.renderer.transform.localScale = new Vector3(item.baseScale.x * shimmer * sMul, item.baseScale.y * sMul, 1f);
                item.renderer.color = new Color(1f, 1f, 1f, alpha);
            }
            else
            {
                float breathe = 0.94f + 0.08f * Mathf.Sin(t * item.speed + item.phase);
                float alpha = Mathf.Clamp01(item.baseAlpha * (0.86f + 0.16f * Mathf.Sin(t * item.speed + item.phase)) * effectiveSparkleIntensity);
                item.renderer.transform.localScale = new Vector3(item.baseScale.x * breathe * sMul, item.baseScale.y * breathe * sMul, 1f);
                item.renderer.color = new Color(1f, 1f, 1f, alpha);
            }
        }
    }

    private float GetEffectiveSparkleIntensity()
    {
        return Mathf.Max(0f, sparkleIntensity) * Mathf.Clamp(_constellationScale, 0.5f, 1.25f);
    }

    public void Collect()
    {
        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        if (destroyOnPickup)
            Destroy(gameObject);
        else
            gameObject.SetActive(false);
    }

    private void BuildSparkleConstellation()
    {
        _starTex = CreateFourPointStarTexture(128);
        _streakTex = CreateHorizontalStreakTexture(128, 16);
        _haloTex = CreateSoftHaloTexture(128);

        _starSprite = Sprite.Create(_starTex, new Rect(0, 0, _starTex.width, _starTex.height), new Vector2(0.5f, 0.5f), 128f);
        _streakSprite = Sprite.Create(_streakTex, new Rect(0, 0, _streakTex.width, _streakTex.height), new Vector2(0.5f, 0.5f), 128f);
        _haloSprite = Sprite.Create(_haloTex, new Rect(0, 0, _haloTex.width, _haloTex.height), new Vector2(0.5f, 0.5f), 128f);

        Shader sh = Shader.Find("Legacy Shaders/Particles/Additive");
        if (sh == null) sh = Shader.Find("Mobile/Particles/Additive");
        if (sh == null) sh = Shader.Find("Sprites/Default");
        if (sh != null)
            _blingMat = new Material(sh);

        GameObject root = new GameObject("Key_Bling_Constellation");
        root.transform.SetParent(transform, false);
        _blingRoot = root.transform;

        float s = _constellationScale;

        // Soft radial aura halo behind key
        AddBlingSprite("Halo_Center", _haloSprite, new Vector3(0.0f, -0.06f, 0.26f) * s, new Vector2(2.05f, 2.25f), 0.34f, 0.0f, 1.8f, 2, 10);
        AddBlingSprite("Halo_Bow", _haloSprite, new Vector3(0.0f, 0.42f, 0.28f) * s, new Vector2(1.45f, 1.45f), 0.2f, 1.4f, 2.1f, 2, 10);

        // Thin horizontal shimmer streaks behind lower shaft/bit and upper bow
        AddBlingSprite("Streak_Lower_A", _streakSprite, new Vector3(0.02f, -0.36f, 0.14f) * s, new Vector2(1.95f, 0.6f), 0.72f, 0.3f, 2.2f, 1, 12);
        AddBlingSprite("Streak_Lower_B", _streakSprite, new Vector3(0.06f, -0.52f, 0.14f) * s, new Vector2(1.55f, 0.44f), 0.56f, 1.8f, 2.5f, 1, 12);
        AddBlingSprite("Streak_Bow", _streakSprite, new Vector3(0.0f, 0.44f, 0.16f) * s, new Vector2(1.45f, 0.42f), 0.46f, 2.9f, 2.0f, 1, 12);

        // Crisp 4-point concave white sparkle stars matching the reference screenshot
        AddBlingSprite("Star_Hero_UR", _starSprite, new Vector3(0.64f, 0.56f, -0.08f) * s, new Vector2(1.04f, 1.04f), 1.0f, 0.0f, 2.6f, 0, 20);
        AddBlingSprite("Star_Mid_L", _starSprite, new Vector3(-0.56f, 0.14f, -0.10f) * s, new Vector2(0.68f, 0.68f), 0.96f, 1.35f, 3.1f, 0, 20);
        AddBlingSprite("Star_Mid_R", _starSprite, new Vector3(0.34f, 0.14f, -0.12f) * s, new Vector2(0.36f, 0.36f), 0.92f, 2.5f, 3.7f, 0, 20);
        AddBlingSprite("Star_Top_R", _starSprite, new Vector3(0.24f, 0.78f, -0.06f) * s, new Vector2(0.34f, 0.34f), 0.9f, 0.85f, 3.4f, 0, 20);
        AddBlingSprite("Star_Top_L", _starSprite, new Vector3(-0.44f, 0.86f, -0.02f) * s, new Vector2(0.24f, 0.24f), 0.85f, 3.6f, 4.1f, 0, 20);
        AddBlingSprite("Star_Low_L", _starSprite, new Vector3(-0.78f, -0.44f, -0.08f) * s, new Vector2(0.30f, 0.30f), 0.9f, 2.0f, 3.8f, 0, 20);
        AddBlingSprite("Star_Low_R", _starSprite, new Vector3(0.60f, -0.30f, -0.08f) * s, new Vector2(0.28f, 0.28f), 0.86f, 4.4f, 3.5f, 0, 20);
        AddBlingSprite("Star_Top_Tiny", _starSprite, new Vector3(-0.18f, 0.98f, 0.0f) * s, new Vector2(0.16f, 0.16f), 0.8f, 1.7f, 4.5f, 0, 20);
        AddBlingSprite("Star_Bot_Tiny", _starSprite, new Vector3(0.10f, -0.76f, -0.10f) * s, new Vector2(0.17f, 0.17f), 0.82f, 3.1f, 4.3f, 0, 20);
        AddBlingSprite("Star_Far_R", _starSprite, new Vector3(0.76f, 0.24f, -0.04f) * s, new Vector2(0.15f, 0.15f), 0.78f, 5.1f, 4.7f, 0, 20);
    }

    private void AddBlingSprite(
        string spriteName,
        Sprite sprite,
        Vector3 localPos,
        Vector2 baseScale,
        float baseAlpha,
        float phase,
        float speed,
        int kind,
        int sortingOrder)
    {
        GameObject go = new GameObject(spriteName);
        go.transform.SetParent(_blingRoot, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = new Vector3(baseScale.x * _constellationScale, baseScale.y * _constellationScale, 1f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = new Color(1f, 1f, 1f, baseAlpha);
        sr.sortingOrder = sortingOrder;
        sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        sr.receiveShadows = false;
        if (_blingMat != null)
            sr.sharedMaterial = _blingMat;

        _blingItems.Add(new BlingItem
        {
            renderer = sr,
            baseScale = baseScale,
            baseAlpha = baseAlpha,
            phase = phase,
            speed = speed,
            kind = kind
        });
    }

    private static Texture2D CreateFourPointStarTexture(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        float c = (size - 1) * 0.5f;
        Color[] pixels = new Color[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = (x - c) / c;
                float ny = (y - c) / c;
                float ax = Mathf.Abs(nx);
                float ay = Mathf.Abs(ny);
                float r = Mathf.Sqrt(nx * nx + ny * ny);

                float coreGlow = Mathf.Pow(Mathf.Clamp01(1f - r / 0.46f), 2.4f) * 0.85f;
                float hNeedle = Mathf.Pow(Mathf.Clamp01(1f - ax), 1.6f) * Mathf.Exp(-ay * ay * 700f) * 0.92f;
                float vNeedle = Mathf.Pow(Mathf.Clamp01(1f - ay), 1.6f) * Mathf.Exp(-ax * ax * 700f) * 0.92f;
                float concaveDist = Mathf.Pow(ax + 0.0001f, 0.4f) + Mathf.Pow(ay + 0.0001f, 0.4f);
                float sharpStar = Mathf.Clamp01((0.98f - concaveDist) * 7.5f);
                float hotDot = Mathf.Pow(Mathf.Clamp01(1f - r / 0.16f), 1.8f);

                float a = Mathf.Clamp01(Mathf.Max(sharpStar, Mathf.Max(hotDot, Mathf.Max(hNeedle, vNeedle) + coreGlow * 0.6f)));
                pixels[y * size + x] = new Color(1f, 1f, 1f, a);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    private static Texture2D CreateHorizontalStreakTexture(int width, int height)
    {
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        float cx = (width - 1) * 0.5f;
        float cy = (height - 1) * 0.5f;
        Color[] pixels = new Color[width * height];

        for (int y = 0; y < height; y++)
        {
            float dy = Mathf.Abs(y - cy) / cy;
            float vFalloff = Mathf.Pow(Mathf.Clamp01(1f - dy), 2.8f);
            for (int x = 0; x < width; x++)
            {
                float dx = Mathf.Abs(x - cx) / cx;
                float hFalloff = Mathf.Pow(Mathf.Clamp01(1f - dx), 1.5f);
                float a = Mathf.Clamp01(hFalloff * vFalloff * 1.15f);
                pixels[y * width + x] = new Color(1f, 1f, 1f, a);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    private static Texture2D CreateSoftHaloTexture(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        float c = (size - 1) * 0.5f;
        Color[] pixels = new Color[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = (x - c) / c;
                float ny = (y - c) / c;
                float r = Mathf.Sqrt(nx * nx + ny * ny);
                float a = Mathf.Pow(Mathf.Clamp01(1f - r), 2.6f) * 0.92f;
                pixels[y * size + x] = new Color(1f, 1f, 1f, a);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    private static Color GetSoftTintForKeyID(int id)
    {
        switch (id)
        {
            case 2: return new Color(0.91f, 0.97f, 1.0f);  // Crisp white-cyan for Key B
            case 3: return new Color(1.0f, 0.94f, 0.95f);  // Crisp white-rose for Key C
            default: return new Color(1.0f, 0.98f, 0.90f); // Crisp warm-white for Key A
        }
    }

    private void OnDestroy()
    {
        if (_starSprite != null) Destroy(_starSprite);
        if (_streakSprite != null) Destroy(_streakSprite);
        if (_haloSprite != null) Destroy(_haloSprite);
        if (_starTex != null) Destroy(_starTex);
        if (_streakTex != null) Destroy(_streakTex);
        if (_haloTex != null) Destroy(_haloTex);
        if (_blingMat != null) Destroy(_blingMat);
    }
}