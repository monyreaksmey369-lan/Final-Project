using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Interactable : MonoBehaviour
{
    public static bool HasWon { get; private set; }

    private struct HistoryEntry
    {
        public string timeLabel;
        public string message;
    }

    private const string SavedRunsKey = "Asylum1989_WinHistory";
    private const string BestTimeKey = "Asylum1989_BestEscapeSeconds";
    private const string TotalWinsKey = "Asylum1989_TotalWins";

    private static readonly List<HistoryEntry> _runHistory = new List<HistoryEntry>();
    private static int _keysCollectedThisRun = 0;
    private static float _runStartTime = -1f;
    private static bool _runStartLogged = false;
    private static Interactable _winOwner;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        HasWon = false;
        _runHistory.Clear();
        _keysCollectedThisRun = 0;
        _runStartTime = -1f;
        _runStartLogged = false;
        _winOwner = null;
    }

    [Header("Item Info")]
    public string itemName = "Key A";
    [Tooltip("Match this ID to the door's Required Key ID. Key A = 1, Key B = 2, Key C = 3.")]
    public int keyID = 1;

    [Header("Win Target & History (Tick ON for Missing Child)")]
    public bool isWinTarget = false;
    public bool allowPressE = true;
    public bool allowMouseClick = true;
    public bool allowTriggerZone = false;
    public float interactRange = 3.0f;
    public Transform playerTransform;
    public string promptText = "[E] or Click — Rescue the Missing Child";
    public string gameTitle = "The Forgotten Asylum : 1989";
    public string winHeading = "Child Found";
    [TextArea(2, 4)]
    public string winSubtitle = "You avoided the monster and brought the child safely outside before dawn.";
    public float processDuration = 2.2f;
    public bool pauseGameOnWin = true;
    public GameObject monsterToHide;        // Optional: drag your Ghost / Monster here
    public AudioClip winSound;              // Optional: victory audio clip
    public string mainMenuSceneName = "";   // Optional: leave empty to hide Main Menu button

    [Header("Pickup Behavior (For Keys)")]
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
    private Vector3 _visualCenterLocal = new Vector3(0f, 0.88f, 0f);
    private Vector3 _visualSizeLocal = new Vector3(0.8f, 1.52f, 0.4f);
    private float _constellationScale = 1.0f;
    private Transform _blingRoot;
    private Light _blingLight;
    private bool _collected = false;
    private bool _playerInRange = false;
    private bool _isProcessingWin = false;
    private float _processProgress = 0f;
    private float _fadeAlpha = 0f;
    private string _processStepText = "";
    private float _finalEscapeSeconds = 0f;
    private int _activeWinTab = 0; // 0 = Summary, 1 = History
    private Vector2 _historyScroll;
    private List<string> _savedPastRuns = new List<string>();
    private float _bestEscapeSeconds = -1f;
    private int _totalWins = 0;
    private readonly List<BlingItem> _blingItems = new List<BlingItem>();
    public bool IsWinTarget => isWinTarget;

    private Texture2D _pixelTex;
    private Texture2D _starTex;
    private Texture2D _streakTex;
    private Texture2D _haloTex;
    private Sprite _starSprite;
    private Sprite _streakSprite;
    private Sprite _haloSprite;
    private Material _blingMat;

    private void Awake()
    {
        // Keep hover, sparkle bling, and soft light OFF just like your settings
        enableHoverAndSpin = false;
        enableBlingSparkle = false;
        enableSoftLight = false;

        // Reset per-scene run tracking when a new scene loads
        if (_runStartTime < 0f || HasWon)
        {
            HasWon = false;
            _runHistory.Clear();
            _keysCollectedThisRun = 0;
            _runStartTime = Time.time;
            _runStartLogged = false;
            _winOwner = null;
        }

        if (!_runStartLogged)
        {
            _runStartLogged = true;
            LogEvent("Entered The Forgotten Asylum");
        }

        _basePos = transform.position;
        MeasureKeyBounds();

        if (autoAddColliderIfMissing && GetComponentInChildren<Collider>() == null)
        {
            BoxCollider col = gameObject.AddComponent<BoxCollider>();
            col.center = _visualCenterLocal;
            col.size = new Vector3(
                Mathf.Max(0.45f, _visualSizeLocal.x * 1.15f),
                Mathf.Max(0.65f, _visualSizeLocal.y * 1.12f),
                Mathf.Max(0.35f, _visualSizeLocal.z * 1.25f));
        }

        if (playerTransform == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTransform = p.transform;
            else if (Camera.main != null) playerTransform = Camera.main.transform;
        }

        if (isWinTarget)
        {
            _pixelTex = new Texture2D(1, 1);
            _pixelTex.SetPixel(0, 0, Color.white);
            _pixelTex.Apply();
            LoadSavedHistory();
        }

        if (enableBlingSparkle)
            BuildSparkleConstellation();

        _blingLight = GetComponentInChildren<Light>(true);
        if (enableSoftLight && _blingLight == null)
        {
            GameObject lightObj = new GameObject("Key_Soft_Sheen_Light");
            lightObj.transform.SetParent(transform, false);
            lightObj.transform.localPosition = _visualCenterLocal + new Vector3(0f, 0.35f * _constellationScale, 0.45f * _constellationScale);
            _blingLight = lightObj.AddComponent<Light>();
            _blingLight.type = LightType.Point;
            _blingLight.color = GetSoftTintForKeyID(keyID);
            _blingLight.range = 4.0f * _constellationScale;
            _blingLight.intensity = 1.05f;
            _blingLight.shadows = LightShadows.None;
        }
    }

    public static void LogEvent(string message)
    {
        float elapsed = _runStartTime >= 0f ? Mathf.Max(0f, Time.time - _runStartTime) : 0f;
        _runHistory.Add(new HistoryEntry
        {
            timeLabel = FormatTime(elapsed),
            message = message
        });
    }

    private void MeasureKeyBounds()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        bool hasMeshBounds = false;
        Bounds worldBounds = new Bounds();

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] is SpriteRenderer) continue;
            if (!hasMeshBounds)
            {
                worldBounds = renderers[i].bounds;
                hasMeshBounds = true;
            }
            else
            {
                worldBounds.Encapsulate(renderers[i].bounds);
            }
        }

        if (!hasMeshBounds) return;

        Bounds localBounds = new Bounds();
        for (int i = 0; i < 8; i++)
        {
            Vector3 worldCorner = new Vector3(
                (i & 1) == 0 ? worldBounds.min.x : worldBounds.max.x,
                (i & 2) == 0 ? worldBounds.min.y : worldBounds.max.y,
                (i & 4) == 0 ? worldBounds.min.z : worldBounds.max.z);
            Vector3 localCorner = transform.InverseTransformPoint(worldCorner);

            if (i == 0)
                localBounds = new Bounds(localCorner, Vector3.zero);
            else
                localBounds.Encapsulate(localCorner);
        }

        if (localBounds.size.y > 0.05f)
        {
            _visualCenterLocal = localBounds.center;
            _visualSizeLocal = localBounds.size;
            _constellationScale = Mathf.Clamp(localBounds.size.y / 1.52f, 0.25f, 4.0f);
        }
    }

    private void Update()
    {
        if (HasWon || _collected || _isProcessingWin) return;

        if (isWinTarget)
        {
            if (playerTransform != null)
                _playerInRange = Vector3.Distance(playerTransform.position, transform.position) <= interactRange;
            else
                _playerInRange = false;

            if (_playerInRange && allowPressE && Input.GetKeyDown(KeyCode.E))
            {
                StartWinSequence();
            }
        }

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

        bool showBling = !_collected && !HasWon && enableBlingSparkle;
        _blingRoot.gameObject.SetActive(showBling);
        if (!showBling) return;

        float bobOffset = enableHoverAndSpin ? Mathf.Sin(Time.time * hoverSpeed) * hoverAmplitude * 0.15f : 0f;
        _blingRoot.position = transform.TransformPoint(_visualCenterLocal + new Vector3(0f, bobOffset, 0f));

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

    private void OnMouseDown()
    {
        if (!isWinTarget || !allowMouseClick || HasWon || _isProcessingWin) return;
        StartWinSequence();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isWinTarget || !allowTriggerZone || HasWon || _isProcessingWin) return;
        if (other.CompareTag("Player") || (playerTransform != null && other.transform == playerTransform))
        {
            StartWinSequence();
        }
    }

    private float GetEffectiveSparkleIntensity()
    {
        return Mathf.Max(0f, sparkleIntensity) * Mathf.Clamp(_constellationScale, 0.5f, 1.25f);
    }

    public string GetPrompt()
    {
        return isWinTarget ? promptText : $"Press E to pick up {itemName.Trim()}";
    }

    public void Interact()
    {
        Collect();
    }

    public void Collect()
    {
        if (_collected || _isProcessingWin) return;

        if (isWinTarget)
        {
            StartWinSequence();
            return;
        }

        _collected = true;
        _keysCollectedThisRun++;
        LogEvent($"Picked up {itemName.Trim()}");

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        if (destroyOnPickup)
            Destroy(gameObject);
        else
            gameObject.SetActive(false);
    }

    public void StartWinSequence()
    {
        if (HasWon || _isProcessingWin) return;

        _isProcessingWin = true;
        _winOwner = this;
        _activeWinTab = 0;
        _finalEscapeSeconds = _runStartTime >= 0f ? Mathf.Max(0f, Time.time - _runStartTime) : Time.time;

        LogEvent($"Rescued the missing child ({itemName.Trim()})");
        SaveCompletedRun(_finalEscapeSeconds, _keysCollectedThisRun);

        if (winSound != null)
            AudioSource.PlayClipAtPoint(winSound, transform.position, 0.9f);
        else if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, 0.9f);

        if (monsterToHide != null)
            monsterToHide.SetActive(false);

        if (_pixelTex == null)
        {
            _pixelTex = new Texture2D(1, 1);
            _pixelTex.SetPixel(0, 0, Color.white);
            _pixelTex.Apply();
        }

        StartCoroutine(RescueProcessRoutine());
    }

    private IEnumerator RescueProcessRoutine()
    {
        float dur = Mathf.Max(0.6f, processDuration);
        float elapsed = 0f;

        while (elapsed < dur)
        {
            elapsed += Time.unscaledDeltaTime;
            _processProgress = Mathf.Clamp01(elapsed / dur);
            _fadeAlpha = Mathf.SmoothStep(0f, 0.92f, Mathf.Clamp01(_processProgress * 1.15f));

            if (_processProgress < 0.28f)
                _processStepText = "Securing the missing child...";
            else if (_processProgress < 0.62f)
                _processStepText = "Slipping past the monster...";
            else if (_processProgress < 0.9f)
                _processStepText = "Reaching the asylum exit...";
            else
                _processStepText = "Safe outside.";

            yield return null;
        }

        _processProgress = 1f;
        _fadeAlpha = 0.92f;
        _isProcessingWin = false;
        HasWon = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (pauseGameOnWin)
            Time.timeScale = 0f;
    }

    private void LoadSavedHistory()
    {
        _bestEscapeSeconds = PlayerPrefs.GetFloat(BestTimeKey, -1f);
        _totalWins = PlayerPrefs.GetInt(TotalWinsKey, 0);
        _savedPastRuns.Clear();

        string raw = PlayerPrefs.GetString(SavedRunsKey, "");
        if (!string.IsNullOrEmpty(raw))
        {
            string[] lines = raw.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < lines.Length; i++)
                _savedPastRuns.Add(lines[i]);
        }
    }

    private void SaveCompletedRun(float seconds, int keysCount)
    {
        LoadSavedHistory();

        _totalWins++;
        PlayerPrefs.SetInt(TotalWinsKey, _totalWins);

        if (_bestEscapeSeconds < 0f || seconds < _bestEscapeSeconds)
        {
            _bestEscapeSeconds = seconds;
            PlayerPrefs.SetFloat(BestTimeKey, _bestEscapeSeconds);
        }

        string entry = $"Run #{_totalWins}  ·  {FormatTime(seconds)}  ·  {keysCount} key(s) found";
        _savedPastRuns.Insert(0, entry);
        if (_savedPastRuns.Count > 5)
            _savedPastRuns.RemoveRange(5, _savedPastRuns.Count - 5);

        PlayerPrefs.SetString(SavedRunsKey, string.Join("|", _savedPastRuns.ToArray()));
        PlayerPrefs.Save();
    }

    public void ClearSavedHistory()
    {
        PlayerPrefs.DeleteKey(SavedRunsKey);
        PlayerPrefs.DeleteKey(BestTimeKey);
        PlayerPrefs.DeleteKey(TotalWinsKey);
        PlayerPrefs.Save();
        _savedPastRuns.Clear();
        _bestEscapeSeconds = -1f;
        _totalWins = 0;
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        ResetStaticState();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        ResetStaticState();
        if (!string.IsNullOrEmpty(mainMenuSceneName))
            SceneManager.LoadScene(mainMenuSceneName);
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnGUI()
    {
        if (!isWinTarget) return;

        // 1. Prompt near missing child
        if (!HasWon && !_isProcessingWin && _playerInRange)
        {
            GUIStyle promptStyle = new GUIStyle(GUI.skin.box);
            promptStyle.fontSize = 15;
            promptStyle.alignment = TextAnchor.MiddleCenter;
            promptStyle.normal.textColor = new Color(0.98f, 0.95f, 0.88f);
            GUI.Box(new Rect(Screen.width * 0.5f - 190f, Screen.height * 0.68f, 380f, 38f), promptText, promptStyle);
            return;
        }

        if (_winOwner != this || (!_isProcessingWin && !HasWon) || _pixelTex == null) return;

        // Dark dawn backdrop fade
        DrawRect(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0.04f, 0.05f, 0.06f, _fadeAlpha));

        // 2. Rescue Progress State
        if (_isProcessingWin)
        {
            float barW = Mathf.Min(420f, Screen.width - 80f);
            float cx = Screen.width * 0.5f;
            float cy = Screen.height * 0.5f;

            GUI.Label(new Rect(cx - barW * 0.5f, cy - 58f, barW, 24f), gameTitle,
                MakeLabel(13, FontStyle.Normal, TextAnchor.MiddleCenter, new Color(0.84f, 0.74f, 0.52f)));
            GUI.Label(new Rect(cx - barW * 0.5f, cy - 30f, barW, 32f), _processStepText,
                MakeLabel(20, FontStyle.Bold, TextAnchor.MiddleCenter, new Color(0.97f, 0.95f, 0.91f)));

            DrawRect(new Rect(cx - barW * 0.5f, cy + 16f, barW, 4f), new Color(1f, 1f, 1f, 0.16f));
            DrawRect(new Rect(cx - barW * 0.5f, cy + 16f, barW * _processProgress, 4f), new Color(0.92f, 0.72f, 0.34f, 0.96f));
            GUI.Label(new Rect(cx - 60f, cy + 28f, 120f, 22f), $"{Mathf.RoundToInt(_processProgress * 100f)}%",
                MakeLabel(13, FontStyle.Normal, TextAnchor.MiddleCenter, new Color(0.85f, 0.72f, 0.45f)));
            return;
        }

        // 3. Win Screen (Summary + Run History tabs)
        float panelW = Mathf.Min(600f, Screen.width - 40f);
        float panelH = Mathf.Min(460f, Screen.height - 40f);
        float x = (Screen.width - panelW) * 0.5f;
        float y = (Screen.height - panelH) * 0.5f;

        DrawRect(new Rect(x, y, panelW, panelH), new Color(0.08f, 0.09f, 0.11f, 0.94f));
        DrawRect(new Rect(x, y, panelW, 2f), new Color(0.92f, 0.78f, 0.48f, 0.55f));
        DrawRect(new Rect(x, y + panelH - 1f, panelW, 1f), new Color(1f, 1f, 1f, 0.14f));

        GUI.Label(new Rect(x + 28f, y + 20f, panelW - 56f, 22f), gameTitle,
            MakeLabel(13, FontStyle.Normal, TextAnchor.MiddleCenter, new Color(0.84f, 0.74f, 0.52f)));
        GUI.Label(new Rect(x + 28f, y + 44f, panelW - 56f, 48f), winHeading,
            MakeLabel(34, FontStyle.Bold, TextAnchor.MiddleCenter, new Color(0.97f, 0.96f, 0.92f)));

        // Summary / History tab buttons
        float tabW = 148f;
        float tabY = y + 100f;
        if (GUI.Button(new Rect(x + panelW * 0.5f - tabW - 6f, tabY, tabW, 30f), _activeWinTab == 0 ? "• Summary" : "Summary"))
            _activeWinTab = 0;
        if (GUI.Button(new Rect(x + panelW * 0.5f + 6f, tabY, tabW, 30f), _activeWinTab == 1 ? "• Run History" : "Run History"))
            _activeWinTab = 1;

        if (_activeWinTab == 0)
        {
            GUIStyle subStyle = MakeLabel(15, FontStyle.Normal, TextAnchor.MiddleCenter, new Color(0.76f, 0.79f, 0.82f));
            subStyle.wordWrap = true;
            GUI.Label(new Rect(x + 48f, y + 148f, panelW - 96f, 52f), winSubtitle, subStyle);

            float statsY = y + 224f;
            DrawRect(new Rect(x + 40f, statsY, panelW - 80f, 1f), new Color(1f, 1f, 1f, 0.14f));
            DrawRect(new Rect(x + 40f, statsY + 80f, panelW - 80f, 1f), new Color(1f, 1f, 1f, 0.14f));

            float colW = (panelW - 80f) / 4f;
            string bestLabel = _bestEscapeSeconds >= 0f ? FormatTime(_bestEscapeSeconds) : FormatTime(_finalEscapeSeconds);
            DrawStat(x + 40f, statsY + 16f, colW, "Escape Time", FormatTime(_finalEscapeSeconds));
            DrawStat(x + 40f + colW, statsY + 16f, colW, "Keys Found", $"{_keysCollectedThisRun}");
            DrawStat(x + 40f + colW * 2f, statsY + 16f, colW, "Best Time", bestLabel);
            DrawStat(x + 40f + colW * 3f, statsY + 16f, colW, "Total Wins", $"{_totalWins}");

            GUI.Label(new Rect(x + 40f, statsY + 96f, panelW - 80f, 24f),
                "Click Run History above to see your timeline and saved past escapes.",
                MakeLabel(12, FontStyle.Normal, TextAnchor.MiddleCenter, new Color(0.60f, 0.65f, 0.70f)));
        }
        else
        {
            Rect scrollArea = new Rect(x + 36f, y + 146f, panelW - 72f, panelH - 228f);
            float rowH = 26f;
            float totalRows = _runHistory.Count + _savedPastRuns.Count + 4f;
            Rect viewContent = new Rect(0f, 0f, scrollArea.width - 20f, Mathf.Max(scrollArea.height, totalRows * rowH));

            _historyScroll = GUI.BeginScrollView(scrollArea, _historyScroll, viewContent);
            float cy = 4f;

            GUI.Label(new Rect(0f, cy, viewContent.width, 22f), "This Escape Timeline",
                MakeLabel(13, FontStyle.Bold, TextAnchor.MiddleLeft, new Color(0.92f, 0.78f, 0.48f)));
            cy += 24f;

            for (int i = 0; i < _runHistory.Count; i++)
            {
                GUI.Label(new Rect(6f, cy, 62f, 22f), _runHistory[i].timeLabel,
                    MakeLabel(13, FontStyle.Bold, TextAnchor.MiddleLeft, new Color(0.84f, 0.74f, 0.52f)));
                GUI.Label(new Rect(70f, cy, viewContent.width - 74f, 22f), _runHistory[i].message,
                    MakeLabel(13, FontStyle.Normal, TextAnchor.MiddleLeft, new Color(0.92f, 0.93f, 0.95f)));
                cy += 24f;
            }

            cy += 12f;
            GUI.Label(new Rect(0f, cy, viewContent.width, 22f), "Saved Past Wins",
                MakeLabel(13, FontStyle.Bold, TextAnchor.MiddleLeft, new Color(0.92f, 0.78f, 0.48f)));
            cy += 24f;

            if (_savedPastRuns.Count == 0)
            {
                GUI.Label(new Rect(6f, cy, viewContent.width - 10f, 22f), "No previous wins recorded yet.",
                    MakeLabel(13, FontStyle.Normal, TextAnchor.MiddleLeft, new Color(0.62f, 0.66f, 0.70f)));
            }
            else
            {
                for (int i = 0; i < _savedPastRuns.Count; i++)
                {
                    GUI.Label(new Rect(6f, cy, viewContent.width - 10f, 22f), _savedPastRuns[i],
                        MakeLabel(13, FontStyle.Normal, TextAnchor.MiddleLeft, new Color(0.84f, 0.87f, 0.90f)));
                    cy += 24f;
                }
            }

            GUI.EndScrollView();
        }

        // Bottom buttons
        float btnY = y + panelH - 58f;
        float btnH = 38f;
        if (_activeWinTab == 1)
        {
            if (GUI.Button(new Rect(x + panelW * 0.5f - 178f, btnY, 168f, btnH), "Play Again"))
                PlayAgain();
            if (GUI.Button(new Rect(x + panelW * 0.5f + 10f, btnY, 168f, btnH), "Clear History"))
                ClearSavedHistory();
        }
        else if (!string.IsNullOrEmpty(mainMenuSceneName))
        {
            if (GUI.Button(new Rect(x + panelW * 0.5f - 178f, btnY, 168f, btnH), "Play Again"))
                PlayAgain();
            if (GUI.Button(new Rect(x + panelW * 0.5f + 10f, btnY, 168f, btnH), "Main Menu"))
                ReturnToMainMenu();
        }
        else
        {
            if (GUI.Button(new Rect(x + panelW * 0.5f - 84f, btnY, 168f, btnH), "Play Again"))
                PlayAgain();
        }
    }

    private void DrawStat(float sx, float sy, float w, string label, string value)
    {
        GUI.Label(new Rect(sx, sy, w, 20f), label,
            MakeLabel(12, FontStyle.Normal, TextAnchor.MiddleCenter, new Color(0.64f, 0.68f, 0.72f)));
        GUI.Label(new Rect(sx, sy + 22f, w, 28f), value,
            MakeLabel(20, FontStyle.Bold, TextAnchor.MiddleCenter, new Color(0.96f, 0.94f, 0.88f)));
    }

    private static string FormatTime(float seconds)
    {
        int mins = Mathf.FloorToInt(seconds / 60f);
        int secs = Mathf.FloorToInt(seconds % 60f);
        return $"{mins:00}:{secs:00}";
    }

    private static GUIStyle MakeLabel(int size, FontStyle style, TextAnchor align, Color color)
    {
        GUIStyle s = new GUIStyle(GUI.skin.label);
        s.fontSize = size;
        s.fontStyle = style;
        s.alignment = align;
        s.normal.textColor = color;
        return s;
    }

    private void DrawRect(Rect r, Color c)
    {
        Color prev = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, _pixelTex);
        GUI.color = prev;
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

        AddBlingSprite("Halo_Center", _haloSprite, new Vector3(0.0f, -0.06f, 0.26f) * s, new Vector2(2.05f, 2.25f), 0.34f, 0.0f, 1.8f, 2, 10);
        AddBlingSprite("Halo_Bow", _haloSprite, new Vector3(0.0f, 0.42f, 0.28f) * s, new Vector2(1.45f, 1.45f), 0.2f, 1.4f, 2.1f, 2, 10);

        AddBlingSprite("Streak_Lower_A", _streakSprite, new Vector3(0.02f, -0.36f, 0.14f) * s, new Vector2(1.95f, 0.6f), 0.72f, 0.3f, 2.2f, 1, 12);
        AddBlingSprite("Streak_Lower_B", _streakSprite, new Vector3(0.06f, -0.52f, 0.14f) * s, new Vector2(1.55f, 0.44f), 0.56f, 1.8f, 2.5f, 1, 12);
        AddBlingSprite("Streak_Bow", _streakSprite, new Vector3(0.0f, 0.44f, 0.16f) * s, new Vector2(1.45f, 0.42f), 0.46f, 2.9f, 2.0f, 1, 12);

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
            case 2: return new Color(0.91f, 0.97f, 1.0f);
            case 3: return new Color(1.0f, 0.94f, 0.95f);
            default: return new Color(1.0f, 0.98f, 0.90f);
        }
    }

    private void OnDestroy()
    {
        if (_pixelTex != null) Destroy(_pixelTex);
        if (_starSprite != null) Destroy(_starSprite);
        if (_streakSprite != null) Destroy(_streakSprite);
        if (_haloSprite != null) Destroy(_haloSprite);
        if (_starTex != null) Destroy(_starTex);
        if (_streakTex != null) Destroy(_streakTex);
        if (_haloTex != null) Destroy(_haloTex);
        if (_blingMat != null) Destroy(_blingMat);
    }
}