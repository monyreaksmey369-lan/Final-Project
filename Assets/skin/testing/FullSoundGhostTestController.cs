using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Full-activity Khmer Ghost Dancer controller for Unity wired for ALL 8 sounds.
/// Attach to your Khmer_Ghost_Dancer root GameObject.
/// Right-click the component header -> "Auto-Assign All Ghost Sounds" to fill all 8 .WAV clips automatically.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class FullSoundGhostTestController : MonoBehaviour
{
    public enum GhostState
    {
        Patrol,
        Investigate,
        Chase,
        HauntScare
    }

    public enum GhostSoundType
    {
        KhmerDancerFull,
        HauntedTroFiddle,
        CursedChhingGong,
        SpiritRobamChant,
        GhostMoan,
        BhootShriek,
        CreepyLaugh,
        HauntedWindLoop
    }

    [Header("State & Player")]
    public GhostState currentState = GhostState.Patrol;
    public Transform player;

    [Header("All 8 Ghost Dancer Sounds (.WAV from Ghost Kit)")]
    [Tooltip("SoundGhost_Khmer_Dancer_Full_.wav")]
    public AudioClip khmerDancerFullClip;
    [Tooltip("SoundGhost_Haunted_Tro_Fiddle.wav")]
    public AudioClip hauntedTroFiddleClip;
    [Tooltip("SoundGhost_Cursed_Chhing_Gong.wav")]
    public AudioClip cursedChhingGongClip;
    [Tooltip("SoundGhost_Spirit_Robam_Chant.wav")]
    public AudioClip spiritRobamChantClip;
    [Tooltip("SoundGhost_Ghost_Moan.wav")]
    public AudioClip ghostMoanClip;
    [Tooltip("SoundGhost_Bhoot_Shriek.wav")]
    public AudioClip bhootShriekClip;
    [Tooltip("SoundGhost_Creepy_Laugh.wav")]
    public AudioClip creepyLaughClip;
    [Tooltip("SoundGhost_Haunted_Wind.wav (Continuous looping bed)")]
    public AudioClip hauntedWindLoopClip;

    [Header("Sound Mix & Auto Playback")]
    [Range(0f, 1f)] public float windVolume = 0.5f;
    [Range(0f, 1f)] public float sfxVolume = 0.95f;
    public bool playWindOnStart = true;
    public bool playRandomSoundsAutomatically = true;
    public float minRandomSoundDelay = 4.5f;
    public float maxRandomSoundDelay = 9.5f;
    public AudioClip[] extraRandomClips;
    [Tooltip("Press keys 1-8 in Play Mode to test every sound live")]
    public bool enableKeyboardTestKeys = true;

    [Header("3D Sound & Proximity")]
    public float maxHearingDistance = 24f;
    public float minPitch = 0.85f;
    public float maxPitch = 1.15f;

    [Header("Movement & Patrol")]
    public Transform[] patrolPoints;
    public float patrolSpeed = 2.0f;
    public float investigateSpeed = 2.8f;
    public float chaseSpeed = 4.5f;
    public float turnSpeed = 5f;
    public float arriveDistance = 0.7f;

    [Header("Senses (Hearing & Sight)")]
    public float hearingRadius = 15f;
    public float sightRadius = 9f;
    public float scareDistance = 2.6f;
    public float investigateDuration = 5.5f;
    public float scareCooldown = 8f;

    [Header("Ghost Visuals & Soundwave Rings")]
    public Renderer[] ghostRenderers;
    public Transform[] soundWaveRings;
    public Color glowColor = new Color(0.13f, 0.83f, 0.93f);
    public float minEmission = 0.5f;
    public float maxEmission = 3.5f;
    public float hoverAmplitude = 0.14f;
    public float hoverSpeed = 1.6f;
    public float ringExpandAmount = 0.65f;
    public float audioSensitivity = 10f;

    [Header("Haunting Environment FX (Optional)")]
    public Light[] flickerLights;
    public float flickerRadius = 12f;
    public bool fadeGhostWhenFar = false;

    [Header("Khmer Robam Hand Dance Activity")]
    public bool enableHandDance = true;
    public float danceSpeed = 1.5f;
    public float armWaveAngle = 14f;
    public float wristTwirlAngle = 22f;
    public float headSwayAngle = 8f;
    public Transform rightArm;
    public Transform leftArm;
    public Transform rightBangles;
    public Transform leftBangles;
    public Transform rightClaws;
    public Transform leftClaws;
    public Transform headPart;
    public Transform[] headAccessories;
    public Transform rightPuppetString;
    public Transform leftPuppetString;

    private struct CachedTransform
    {
        public Vector3 localPos;
        public Quaternion localRot;
        public Vector3 localScale;
    }

    private AudioSource _windSource;
    private AudioSource _sfxSource;
    private readonly float[] _windSamples = new float[256];
    private readonly float[] _sfxSamples = new float[256];
    private float _smoothedPulse;
    private float _nextSoundTime;
    private float _stateTimer;
    private float _scareCooldownTimer;
    private int _patrolIndex;
    private float _baseY;
    private float _dancePhase;
    private Vector3 _targetPos;
    private Vector3[] _baseRingScales;
    private float[] _baseLightIntensities;
    private MaterialPropertyBlock _mpb;

    private CachedTransform _rightArmBase;
    private CachedTransform _leftArmBase;
    private CachedTransform _rightBanglesBase;
    private CachedTransform _leftBanglesBase;
    private CachedTransform _rightClawsBase;
    private CachedTransform _leftClawsBase;
    private CachedTransform _headBase;
    private CachedTransform[] _headAccBase;
    private CachedTransform _rightStringBase;
    private CachedTransform _leftStringBase;
    private Vector3 _rightStringTopLocal;
    private Vector3 _leftStringTopLocal;
    private float _rightStringBaseLen = 1f;
    private float _leftStringBaseLen = 1.55f;

    private static readonly int AudioPulseId = Shader.PropertyToID("_AudioPulse");
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
    private static readonly int ColorId = Shader.PropertyToID("_BaseColor");

    private static readonly List<FullSoundGhostTestController> AllGhosts = new();

    private void OnEnable() => AllGhosts.Add(this);
    private void OnDisable() => AllGhosts.Remove(this);

    private void Awake()
    {
        SetupAudioSources();

        _baseY = transform.position.y;
        _mpb = new MaterialPropertyBlock();

        if (player == null)
        {
            GameObject pObj = GameObject.FindGameObjectWithTag("Player");
            if (pObj != null) player = pObj.transform;
        }

        if (soundWaveRings != null && soundWaveRings.Length > 0)
        {
            _baseRingScales = new Vector3[soundWaveRings.Length];
            for (int i = 0; i < soundWaveRings.Length; i++)
            {
                if (soundWaveRings[i] != null)
                    _baseRingScales[i] = soundWaveRings[i].localScale;
            }
        }

        if (flickerLights != null && flickerLights.Length > 0)
        {
            _baseLightIntensities = new float[flickerLights.Length];
            for (int i = 0; i < flickerLights.Length; i++)
            {
                if (flickerLights[i] != null)
                    _baseLightIntensities[i] = flickerLights[i].intensity;
            }
        }

        _targetPos = (patrolPoints != null && patrolPoints.Length > 0 && patrolPoints[0] != null)
            ? patrolPoints[0].position
            : transform.position;

        InitHandDanceRig();
        StartInitialSounds();
        ScheduleNextRandomSound();
    }

    private void SetupAudioSources()
    {
        AudioSource[] existing = GetComponents<AudioSource>();
        if (existing.Length == 0)
        {
            Debug.LogError("[FullSoundGhostTestController] Missing AudioSource; add at least one AudioSource to the ghost.");
            _windSource = gameObject.AddComponent<AudioSource>();
        }
        else
        {
            _windSource = existing[0];
        }
        Configure3DSource(_windSource);
        _windSource.loop = true;
        _windSource.volume = windVolume;

        if (existing.Length > 1)
            _sfxSource = existing[1];
        else
            _sfxSource = gameObject.AddComponent<AudioSource>();

        Configure3DSource(_sfxSource);
        _sfxSource.loop = false;
        _sfxSource.volume = sfxVolume;
    }

    private void Configure3DSource(AudioSource src)
    {
        src.playOnAwake = false;
        src.spatialBlend = 1f;
        src.rolloffMode = AudioRolloffMode.Logarithmic;
        src.minDistance = 1.6f;
        src.maxDistance = maxHearingDistance;
    }

    private void StartInitialSounds()
    {
        if (playWindOnStart && hauntedWindLoopClip != null)
        {
            _windSource.clip = hauntedWindLoopClip;
            _windSource.Play();
        }
        if (khmerDancerFullClip != null)
            _sfxSource.PlayOneShot(khmerDancerFullClip, sfxVolume * 0.85f);
    }

    public static void BroadcastSound(Vector3 worldPosition, float loudness)
    {
        for (int i = 0; i < AllGhosts.Count; i++)
            AllGhosts[i].OnSoundHeard(worldPosition, loudness);
    }

    public void OnSoundHeard(Vector3 worldPosition, float loudness)
    {
        if (loudness < 0.12f) return;

        float range = hearingRadius * Mathf.Clamp(loudness, 0.3f, 2f);
        if (Vector3.Distance(transform.position, worldPosition) > range) return;

        _targetPos = new Vector3(worldPosition.x, _baseY, worldPosition.z);
        _stateTimer = investigateDuration;

        if (loudness >= 0.75f && currentState != GhostState.Chase)
        {
            currentState = GhostState.Chase;
            PlayChaseSound();
        }
        else if (currentState == GhostState.Patrol)
        {
            currentState = GhostState.Investigate;
            PlayInvestigateSound();
        }
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        if (_scareCooldownTimer > 0f) _scareCooldownTimer -= dt;

        if (enableKeyboardTestKeys)
            HandleTestKeys();

        float windRms = MeasureSourceRms(_windSource, _windSamples);
        float sfxRms = MeasureSourceRms(_sfxSource, _sfxSamples);
        float targetPulse = Mathf.Clamp01(Mathf.Max(windRms * 0.55f, sfxRms) * audioSensitivity);
        _smoothedPulse = Mathf.Lerp(_smoothedPulse, targetPulse, dt * 12f);

        float playerDist = player != null ? Vector3.Distance(transform.position, player.position) : 999f;
        UpdateBrain(playerDist, dt);
        UpdateMovementAndHover(dt);
        UpdateAudioActivity(playerDist);
        UpdateVisuals(playerDist, dt);
        UpdateHandDance(dt);
        UpdateLightFlicker();
    }

    private float MeasureSourceRms(AudioSource src, float[] buffer)
    {
        if (src == null || !src.isPlaying) return 0f;
        src.GetOutputData(buffer, 0);
        float sumSq = 0f;
        for (int i = 0; i < buffer.Length; i++)
            sumSq += buffer[i] * buffer[i];
        return Mathf.Sqrt(sumSq / buffer.Length);
    }

    private void HandleTestKeys()
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Alpha1)) PlaySound(GhostSoundType.KhmerDancerFull);
        if (Input.GetKeyDown(KeyCode.Alpha2)) PlaySound(GhostSoundType.HauntedTroFiddle);
        if (Input.GetKeyDown(KeyCode.Alpha3)) PlaySound(GhostSoundType.CursedChhingGong);
        if (Input.GetKeyDown(KeyCode.Alpha4)) PlaySound(GhostSoundType.SpiritRobamChant);
        if (Input.GetKeyDown(KeyCode.Alpha5)) PlaySound(GhostSoundType.GhostMoan);
        if (Input.GetKeyDown(KeyCode.Alpha6)) PlaySound(GhostSoundType.BhootShriek);
        if (Input.GetKeyDown(KeyCode.Alpha7)) PlaySound(GhostSoundType.CreepyLaugh);
        if (Input.GetKeyDown(KeyCode.Alpha8)) ToggleHauntedWind();
#endif
    }

    public void PlaySound(GhostSoundType type, float volumeScale = 1f)
    {
        if (type == GhostSoundType.HauntedWindLoop)
        {
            ToggleHauntedWind();
            return;
        }
        AudioClip clip = GetClip(type);
        if (clip != null)
            _sfxSource.PlayOneShot(clip, Mathf.Clamp01(sfxVolume * volumeScale));
    }

    public void PlayKhmerDancerFull() => PlaySound(GhostSoundType.KhmerDancerFull);
    public void PlayHauntedTroFiddle() => PlaySound(GhostSoundType.HauntedTroFiddle);
    public void PlayCursedChhingGong() => PlaySound(GhostSoundType.CursedChhingGong);
    public void PlaySpiritRobamChant() => PlaySound(GhostSoundType.SpiritRobamChant);
    public void PlayGhostMoan() => PlaySound(GhostSoundType.GhostMoan);
    public void PlayBhootShriek() => PlaySound(GhostSoundType.BhootShriek);
    public void PlayCreepyLaugh() => PlaySound(GhostSoundType.CreepyLaugh);

    public void ToggleHauntedWind()
    {
        if (hauntedWindLoopClip == null) return;
        if (_windSource.isPlaying)
        {
            _windSource.Stop();
        }
        else
        {
            _windSource.clip = hauntedWindLoopClip;
            _windSource.volume = windVolume;
            _windSource.Play();
        }
    }

    public void StopAllSounds()
    {
        if (_windSource != null) _windSource.Stop();
        if (_sfxSource != null) _sfxSource.Stop();
    }

    private AudioClip GetClip(GhostSoundType type) => type switch
    {
        GhostSoundType.KhmerDancerFull => khmerDancerFullClip,
        GhostSoundType.HauntedTroFiddle => hauntedTroFiddleClip,
        GhostSoundType.CursedChhingGong => cursedChhingGongClip,
        GhostSoundType.SpiritRobamChant => spiritRobamChantClip,
        GhostSoundType.GhostMoan => ghostMoanClip,
        GhostSoundType.BhootShriek => bhootShriekClip,
        GhostSoundType.CreepyLaugh => creepyLaughClip,
        GhostSoundType.HauntedWindLoop => hauntedWindLoopClip,
        _ => null
    };

    private void UpdateBrain(float playerDist, float dt)
    {
        if (player != null)
        {
            if (playerDist <= scareDistance && _scareCooldownTimer <= 0f)
            {
                TriggerScare();
                return;
            }
            if (playerDist <= sightRadius)
            {
                _targetPos = new Vector3(player.position.x, _baseY, player.position.z);
                _stateTimer = investigateDuration;
                if (currentState != GhostState.Chase && currentState != GhostState.HauntScare)
                {
                    currentState = GhostState.Chase;
                    PlayChaseSound();
                }
            }
        }

        switch (currentState)
        {
            case GhostState.Investigate:
            case GhostState.Chase:
            case GhostState.HauntScare:
                _stateTimer -= dt;
                if (_stateTimer <= 0f && (currentState == GhostState.HauntScare || playerDist > sightRadius))
                {
                    currentState = GhostState.Patrol;
                    PickNextPatrolPoint();
                }
                break;
        }
    }

    private void UpdateMovementAndHover(float dt)
    {
        float speed = currentState switch
        {
            GhostState.Chase => chaseSpeed,
            GhostState.Investigate => investigateSpeed,
            GhostState.HauntScare => 0f,
            _ => patrolSpeed,
        };

        Vector3 pos = transform.position;
        Vector3 toTarget = new Vector3(_targetPos.x - pos.x, 0f, _targetPos.z - pos.z);

        if (speed > 0f && toTarget.sqrMagnitude > arriveDistance * arriveDistance)
        {
            Vector3 dir = toTarget.normalized;
            pos += dir * (speed * dt);
            Quaternion look = Quaternion.LookRotation(dir, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, dt * turnSpeed);
        }
        else if (currentState == GhostState.Patrol)
        {
            PickNextPatrolPoint();
        }
        else if (currentState == GhostState.HauntScare && player != null)
        {
            Vector3 lookDir = player.position - pos;
            lookDir.y = 0f;
            if (lookDir.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), dt * 10f);
        }

        float bob = Mathf.Sin(Time.time * hoverSpeed) * hoverAmplitude;
        pos.y = _baseY + bob + _smoothedPulse * 0.1f;
        transform.position = pos;
    }

    private void UpdateAudioActivity(float playerDist)
    {
        float proximity = 1f - Mathf.Clamp01(playerDist / maxHearingDistance);
        float statePitchBoost = currentState == GhostState.HauntScare ? 0.14f : (currentState == GhostState.Chase ? 0.06f : 0f);
        float targetPitch = Mathf.Lerp(minPitch, maxPitch, proximity * 0.65f + _smoothedPulse * 0.25f) + statePitchBoost;

        _windSource.volume = windVolume * Mathf.Lerp(0.45f, 1f, proximity);
        _windSource.pitch = Mathf.Lerp(0.88f, 1.08f, proximity);
        _sfxSource.pitch = targetPitch;

        if (playRandomSoundsAutomatically && Time.time >= _nextSoundTime && currentState != GhostState.HauntScare)
        {
            if (currentState == GhostState.Chase)
                PlayChaseSound();
            else if (currentState == GhostState.Investigate)
                PlayInvestigateSound();
            else
                PlayRandomAmbientClip();

            ScheduleNextRandomSound();
        }
    }

    private void PlayRandomAmbientClip()
    {
        var pool = new List<AudioClip>();
        AddIfNotNull(pool, khmerDancerFullClip);
        AddIfNotNull(pool, hauntedTroFiddleClip);
        AddIfNotNull(pool, cursedChhingGongClip);
        AddIfNotNull(pool, spiritRobamChantClip);
        AddIfNotNull(pool, ghostMoanClip);
        AddIfNotNull(pool, creepyLaughClip);
        if (extraRandomClips != null)
        {
            foreach (var c in extraRandomClips)
                AddIfNotNull(pool, c);
        }
        PlayFromPool(pool, sfxVolume * 0.9f);
    }

    private void PlayInvestigateSound()
    {
        var pool = new List<AudioClip>();
        AddIfNotNull(pool, spiritRobamChantClip);
        AddIfNotNull(pool, cursedChhingGongClip);
        AddIfNotNull(pool, ghostMoanClip);
        PlayFromPool(pool, sfxVolume * 0.9f);
    }

    private void PlayChaseSound()
    {
        var pool = new List<AudioClip>();
        AddIfNotNull(pool, ghostMoanClip);
        AddIfNotNull(pool, hauntedTroFiddleClip);
        AddIfNotNull(pool, creepyLaughClip);
        AddIfNotNull(pool, khmerDancerFullClip);
        PlayFromPool(pool, sfxVolume);
    }

    public void TriggerScare()
    {
        currentState = GhostState.HauntScare;
        _stateTimer = 2.0f;
        _scareCooldownTimer = scareCooldown;

        AudioClip scare = bhootShriekClip != null
            ? bhootShriekClip
            : (creepyLaughClip != null ? creepyLaughClip : ghostMoanClip);

        if (scare != null)
            _sfxSource.PlayOneShot(scare, sfxVolume);
        else
            PlayRandomAmbientClip();
    }

    private static void AddIfNotNull(List<AudioClip> list, AudioClip clip)
    {
        if (clip != null) list.Add(clip);
    }

    private void PlayFromPool(List<AudioClip> pool, float vol)
    {
        if (pool.Count == 0) return;
        _sfxSource.PlayOneShot(pool[Random.Range(0, pool.Count)], vol);
    }

    private void UpdateVisuals(float playerDist, float dt)
    {
        float emission = Mathf.Lerp(minEmission, maxEmission, _smoothedPulse);
        float scareBoost = currentState == GhostState.HauntScare ? 1.8f : 1f;
        float alpha = fadeGhostWhenFar
            ? Mathf.Lerp(0.18f, 0.92f, 1f - Mathf.Clamp01(playerDist / maxHearingDistance))
            : 0.78f;

        if (ghostRenderers != null)
        {
            foreach (var r in ghostRenderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(_mpb);
                _mpb.SetFloat(AudioPulseId, Mathf.Clamp01(_smoothedPulse * scareBoost));
                _mpb.SetColor(EmissionColorId, glowColor * (emission * scareBoost));
                if (fadeGhostWhenFar)
                    _mpb.SetColor(ColorId, new Color(glowColor.r, glowColor.g, glowColor.b, alpha));
                r.SetPropertyBlock(_mpb);
            }
        }

        if (soundWaveRings != null && _baseRingScales != null)
        {
            for (int i = 0; i < soundWaveRings.Length; i++)
            {
                Transform ring = soundWaveRings[i];
                if (ring == null) continue;

                float wave = Mathf.Sin(Time.time * (2f + i * 0.6f) + i * 1.4f) * 0.05f;
                float expand = 1f + wave + (_smoothedPulse * scareBoost) * ringExpandAmount * (1f + i * 0.25f);
                ring.localScale = new Vector3(
                    _baseRingScales[i].x * expand,
                    _baseRingScales[i].y,
                    _baseRingScales[i].z * expand
                );
                ring.Rotate(Vector3.up, (30f + i * 18f + _smoothedPulse * 140f) * dt, Space.Self);
            }
        }
    }

    private void UpdateLightFlicker()
    {
        if (flickerLights == null || _baseLightIntensities == null) return;
        for (int i = 0; i < flickerLights.Length; i++)
        {
            Light l = flickerLights[i];
            if (l == null) continue;

            float d = Vector3.Distance(transform.position, l.transform.position);
            if (d < flickerRadius)
            {
                float strength = 1f - (d / flickerRadius);
                float noise = Mathf.PerlinNoise(Time.time * 18f + i * 7.3f, 0.5f);
                float cut = noise < (0.28f + _smoothedPulse * 0.35f) ? (1f - strength * 0.85f) : 1f;
                l.intensity = _baseLightIntensities[i] * cut;
            }
            else
            {
                l.intensity = _baseLightIntensities[i];
            }
        }
    }

    private void PickNextPatrolPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        _patrolIndex = (_patrolIndex + 1) % patrolPoints.Length;
        if (patrolPoints[_patrolIndex] != null)
            _targetPos = new Vector3(patrolPoints[_patrolIndex].position.x, _baseY, patrolPoints[_patrolIndex].position.z);
    }

    private void ScheduleNextRandomSound()
    {
        float delay = Random.Range(minRandomSoundDelay, maxRandomSoundDelay);
        if (currentState == GhostState.Chase) delay *= 0.6f;
        _nextSoundTime = Time.time + delay;
    }

    private void InitHandDanceRig()
    {
        if (rightArm == null) rightArm = FindChildByName(transform, "Dancer_Arm_RightHigh");
        if (leftArm == null) leftArm = FindChildByName(transform, "Dancer_Arm_LeftWide");
        if (rightBangles == null) rightBangles = FindChildByName(transform, "Dancer_Bangles_Right");
        if (leftBangles == null) leftBangles = FindChildByName(transform, "Dancer_Bangles_Left");
        if (rightClaws == null) rightClaws = FindChildByName(transform, "Dancer_Claws_Right");
        if (leftClaws == null) leftClaws = FindChildByName(transform, "Dancer_Claws_Left");
        if (headPart == null) headPart = FindChildByName(transform, "Dancer_Head");
        if (rightPuppetString == null) rightPuppetString = FindChildByName(transform, "Dancer_String_Right");
        if (leftPuppetString == null) leftPuppetString = FindChildByName(transform, "Dancer_String_Left");

        if (headAccessories == null || headAccessories.Length == 0)
        {
            string[] accNames =
            {
                "Dancer_Eye_Left",
                "Dancer_Eye_Right",
                "Dancer_Mouth_Chant",
                "Dancer_Mokot_Crown",
                "Dancer_Crown_Ear_L",
                "Dancer_Crown_Ear_R"
            };
            var found = new List<Transform>();
            foreach (string n in accNames)
            {
                Transform t = FindChildByName(transform, n);
                if (t != null) found.Add(t);
            }
            headAccessories = found.ToArray();
        }

        if (rightArm != null) _rightArmBase = CaptureTransform(rightArm);
        if (leftArm != null) _leftArmBase = CaptureTransform(leftArm);
        if (rightBangles != null) _rightBanglesBase = CaptureTransform(rightBangles);
        if (leftBangles != null) _leftBanglesBase = CaptureTransform(leftBangles);
        if (rightClaws != null) _rightClawsBase = CaptureTransform(rightClaws);
        if (leftClaws != null) _leftClawsBase = CaptureTransform(leftClaws);
        if (headPart != null) _headBase = CaptureTransform(headPart);

        if (headAccessories != null && headAccessories.Length > 0)
        {
            _headAccBase = new CachedTransform[headAccessories.Length];
            for (int i = 0; i < headAccessories.Length; i++)
            {
                if (headAccessories[i] != null)
                    _headAccBase[i] = CaptureTransform(headAccessories[i]);
            }
        }

        if (rightPuppetString != null)
        {
            _rightStringBase = CaptureTransform(rightPuppetString);
            _rightStringTopLocal = _rightStringBase.localPos + Vector3.up * (_rightStringBaseLen * 0.5f);
            if (rightBangles != null)
                _rightStringBaseLen = Mathf.Max(0.2f, Vector3.Distance(_rightStringTopLocal, _rightBanglesBase.localPos));
        }

        if (leftPuppetString != null)
        {
            _leftStringBase = CaptureTransform(leftPuppetString);
            _leftStringTopLocal = _leftStringBase.localPos + Vector3.up * (_leftStringBaseLen * 0.5f);
            if (leftBangles != null)
                _leftStringBaseLen = Mathf.Max(0.2f, Vector3.Distance(_leftStringTopLocal, _leftBanglesBase.localPos));
        }
    }

    private void UpdateHandDance(float dt)
    {
        if (!enableHandDance) return;

        float scareBoost = currentState == GhostState.HauntScare ? 1.5f : 1f;
        float speedMult = (1f + _smoothedPulse * 0.45f) * scareBoost;
        _dancePhase += dt * danceSpeed * speedMult;
        float t = _dancePhase;

        float pulseAmp = 1f + _smoothedPulse * 0.65f;

        Quaternion rightQuat = Quaternion.Euler(
            Mathf.Cos(t * 0.76f) * (armWaveAngle * 0.42f),
            Mathf.Sin(t * 0.56f) * (armWaveAngle * 0.65f),
            Mathf.Sin(t) * armWaveAngle * pulseAmp
        );

        Vector3 rightWristLocal = _rightBanglesBase.localPos;
        if (rightArm != null)
        {
            Vector3 pivot = _rightArmBase.localPos;
            rightArm.localRotation = rightQuat * _rightArmBase.localRot;

            if (rightBangles != null)
            {
                ApplyJointedLocal(rightBangles, _rightBanglesBase, pivot, rightQuat);
                rightWristLocal = rightBangles.localPosition;
            }

            if (rightClaws != null)
            {
                Vector3 clawBase = pivot + rightQuat * (_rightClawsBase.localPos - pivot);
                Quaternion wristTwirl = Quaternion.Euler(
                    Mathf.Sin(t * 1.48f) * (wristTwirlAngle * 0.65f),
                    Mathf.Cos(t * 1.15f) * (wristTwirlAngle * 0.9f),
                    Mathf.Sin(t * 1.72f) * wristTwirlAngle * pulseAmp
                );
                rightClaws.localPosition = rightWristLocal + wristTwirl * (clawBase - rightWristLocal);
                rightClaws.localRotation = rightQuat * wristTwirl * _rightClawsBase.localRot;
            }
        }

        Quaternion leftQuat = Quaternion.Euler(
            Mathf.Cos(t * 0.76f + 1.8f) * (armWaveAngle * 0.42f),
            Mathf.Sin(t * 0.56f + 2.4f) * (armWaveAngle * 0.72f),
            Mathf.Sin(t + Mathf.PI) * (armWaveAngle * 1.08f) * pulseAmp
        );

        Vector3 leftWristLocal = _leftBanglesBase.localPos;
        if (leftArm != null)
        {
            Vector3 pivot = _leftArmBase.localPos;
            leftArm.localRotation = leftQuat * _leftArmBase.localRot;

            if (leftBangles != null)
            {
                ApplyJointedLocal(leftBangles, _leftBanglesBase, pivot, leftQuat);
                leftWristLocal = leftBangles.localPosition;
            }

            if (leftClaws != null)
            {
                Vector3 clawBase = pivot + leftQuat * (_leftClawsBase.localPos - pivot);
                Quaternion wristTwirl = Quaternion.Euler(
                    Mathf.Sin(t * 1.48f + 1.5f) * (wristTwirlAngle * 0.65f),
                    Mathf.Cos(t * 1.15f + 1.2f) * (wristTwirlAngle * 0.92f),
                    Mathf.Sin(t * 1.72f + Mathf.PI) * (wristTwirlAngle * 1.05f) * pulseAmp
                );
                leftClaws.localPosition = leftWristLocal + wristTwirl * (clawBase - leftWristLocal);
                leftClaws.localRotation = leftQuat * wristTwirl * _leftClawsBase.localRot;
            }
        }

        if (rightPuppetString != null && rightBangles != null)
            UpdatePuppetString(rightPuppetString, _rightStringBase, _rightStringTopLocal, rightWristLocal, _rightStringBaseLen);

        if (leftPuppetString != null && leftBangles != null)
            UpdatePuppetString(leftPuppetString, _leftStringBase, _leftStringTopLocal, leftWristLocal, _leftStringBaseLen);

        if (headPart != null)
        {
            Vector3 headPivot = _headBase.localPos + new Vector3(0.03f, -0.14f, -0.01f);
            Quaternion headQuat = Quaternion.Euler(
                Mathf.Sin(t * 0.62f) * (headSwayAngle * 0.35f),
                Mathf.Sin(t * 0.44f) * (headSwayAngle * 1.1f),
                Mathf.Sin(t * 0.58f) * headSwayAngle * (0.85f + _smoothedPulse * 0.4f)
            );
            ApplyJointedLocal(headPart, _headBase, headPivot, headQuat);

            if (headAccessories != null && _headAccBase != null)
            {
                for (int i = 0; i < headAccessories.Length; i++)
                {
                    if (headAccessories[i] != null)
                        ApplyJointedLocal(headAccessories[i], _headAccBase[i], headPivot, headQuat);
                }
            }
        }
    }

    private static CachedTransform CaptureTransform(Transform tr)
    {
        return new CachedTransform
        {
            localPos = tr.localPosition,
            localRot = tr.localRotation,
            localScale = tr.localScale
        };
    }

    private static void ApplyJointedLocal(Transform tr, CachedTransform baseTr, Vector3 pivotLocal, Quaternion deltaQuat)
    {
        tr.localPosition = pivotLocal + deltaQuat * (baseTr.localPos - pivotLocal);
        tr.localRotation = deltaQuat * baseTr.localRot;
    }

    private static void UpdatePuppetString(Transform strTr, CachedTransform baseTr, Vector3 topAnchorLocal, Vector3 wristLocal, float baseLen)
    {
        Vector3 dir = topAnchorLocal - wristLocal;
        float len = Mathf.Max(0.2f, dir.magnitude);
        strTr.localPosition = (topAnchorLocal + wristLocal) * 0.5f;
        strTr.localRotation = Quaternion.FromToRotation(Vector3.up, dir / len);
        strTr.localScale = new Vector3(
            baseTr.localScale.x,
            (len / Mathf.Max(0.1f, baseLen)) * baseTr.localScale.y,
            baseTr.localScale.z
        );
    }

    private static Transform FindChildByName(Transform parent, string targetName)
    {
        if (parent.name == targetName) return parent;
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform found = FindChildByName(parent.GetChild(i), targetName);
            if (found != null) return found;
        }
        return null;
    }

#if UNITY_EDITOR
    [ContextMenu("Auto-Assign All Ghost Sounds")]
    private void AutoAssignAllGhostSounds()
    {
        string[] guids = AssetDatabase.FindAssets("t:AudioClip");
        int count = 0;
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string lower = System.IO.Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip == null) continue;

            if (lower.Contains("khmer_dancer") && khmerDancerFullClip == null) { khmerDancerFullClip = clip; count++; }
            else if (lower.Contains("tro_fiddle") && hauntedTroFiddleClip == null) { hauntedTroFiddleClip = clip; count++; }
            else if ((lower.Contains("chhing") || lower.Contains("gong")) && cursedChhingGongClip == null) { cursedChhingGongClip = clip; count++; }
            else if ((lower.Contains("robam") || lower.Contains("chant")) && spiritRobamChantClip == null) { spiritRobamChantClip = clip; count++; }
            else if (lower.Contains("ghost_moan") && ghostMoanClip == null) { ghostMoanClip = clip; count++; }
            else if ((lower.Contains("shriek") || lower.Contains("bhoot")) && bhootShriekClip == null) { bhootShriekClip = clip; count++; }
            else if (lower.Contains("laugh") && creepyLaughClip == null) { creepyLaughClip = clip; count++; }
            else if (lower.Contains("haunted_wind") && hauntedWindLoopClip == null) { hauntedWindLoopClip = clip; count++; }
        }
        EditorUtility.SetDirty(this);
        Debug.Log($"[FullSoundGhostTestController] Auto-assigned {count} ghost sound clip(s).");
    }
#endif

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, hearingRadius);
        Gizmos.color = new Color(1f, 0.8f, 0.2f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, sightRadius);
        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.6f);
        Gizmos.DrawWireSphere(transform.position, scareDistance);
    }
}