using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

/// <summary>
/// Ljus för dioramor. Studenterna ändrar ljuset här i stället för direkt i Light-komponenten.
/// Skript-inställningarna skriver över Light-komponenten, så att skuggor och prestanda
/// alltid är anpassade för mobil-AR.
///
/// Räckvidden anges i modellens skala (samma enheter som modellerna innan de skalas ner).
/// Modellskalan hämtas från DioramaScale på dioramats rot (t.ex. Cardboardbox = 0.1).
/// Light-komponenten döljs i Inspector så att man inte ändrar den av misstag.
/// </summary>
[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(Light))]
public class DioramaLight : MonoBehaviour
{
    public enum LightEffect
    {
        [InspectorName("Ingen")] None,
        [InspectorName("Blinka")] Blink,
        [InspectorName("Pulsera")] Pulse,
        [InspectorName("Fladdra (eld/trasig lampa)")] Flicker
    }

    // ---------- Ljus ----------
    [Tooltip("Ljusets färg.")]
    public Color color = new Color(1f, 0.9f, 0.75f);

    [Tooltip("Hur starkt ljuset är.")]
    [Range(0f, 8f)] public float intensity = 1.5f;

    [Tooltip("Hur långt ljuset når, i modellens skala (samma enheter som dina modeller innan de skalats ner).")]
    [Min(0.01f)] public float range = 10f;

    [Tooltip("Hur bred ljuskäglan är i grader. Gäller bara spotlight.")]
    [Range(1f, 179f)] public float spotAngle = 50f;

    // ---------- Skuggor ----------
    [Tooltip("Ska ljuset kasta skuggor? Kostar prestanda – använd på ett fåtal ljus.")]
    public bool castShadows = true;

    [Tooltip("Hur mörka skuggorna blir. 1 = helt svarta.")]
    [Range(0f, 1f)] public float shadowStrength = 0.8f;

    [Tooltip("Mjuka kanter på skuggorna. Snyggare men tyngre för telefonen.")]
    public bool softShadows = false;

    // ---------- Effekt ----------
    [Tooltip("Animering av ljuset när appen körs.")]
    public LightEffect effect = LightEffect.None;

    [Tooltip("Hur snabbt effekten går (ungefär gånger per sekund).")]
    [Min(0.01f)] public float speed = 1f;

    [Tooltip("Hur svagt ljuset blir som lägst, i andel av Styrka (0 = släckt).")]
    [Range(0f, 1f)] public float minIntensity = 0.2f;

    [Tooltip("Låt varje ljus starta på olika ställe i effekten, så att flera ljus inte blinkar i takt.")]
    public bool randomStart = true;

    [Tooltip("Visa effekten i Scene-vyn utan att trycka Play. Ljuset återställs automatiskt när scenen sparas.")]
    public bool previewInEditor = false;

    [Header("Avancerat")]
    [Tooltip("Visa Light-komponenten i Inspector. Ändringar där skrivs ändå över av det här skriptet.")]
    public bool showLightComponent = false;

    Light _light;
    float _timeOffset;

    public Light Light => _light != null ? _light : (_light = GetComponent<Light>());

    /// <summary>Räckvidd i världen (meter) efter dioramats modellskala.</summary>
    public float WorldRange => range * DioramaScale.For(this);

    void Awake()
    {
        _timeOffset = randomStart ? Random.Range(0f, 100f) : 0f;
    }

    void OnEnable()
    {
        Apply();
#if UNITY_EDITOR
        EditorSceneManager.sceneSaving += OnSceneSaving;
        PrefabStage.prefabSaving += OnPrefabSaving;
        EditorApplication.update += EditorPreviewUpdate;
#endif
    }

    void OnDisable()
    {
#if UNITY_EDITOR
        EditorSceneManager.sceneSaving -= OnSceneSaving;
        PrefabStage.prefabSaving -= OnPrefabSaving;
        EditorApplication.update -= EditorPreviewUpdate;
        if (!Application.isPlaying) Apply();
#endif
    }

    void OnValidate() => Apply();

    void Update()
    {
        if (!Application.isPlaying)
        {
            // I editorn: följ med om modellskalan ändras.
            if (!IsPreviewing) Apply();
            return;
        }

        ApplyEffect(Time.time);
    }

    void ApplyEffect(float time)
    {
        var l = Light;
        float factor = EffectFactor((time + _timeOffset) * speed);
        l.intensity = intensity * factor;
        // Stäng av helt när det är släckt så att skuggkartan inte renderas i onödan.
        l.enabled = factor > 0.001f;
    }

#if UNITY_EDITOR
    bool _wasPreviewing;

    bool IsPreviewing => previewInEditor && effect != LightEffect.None && !Application.isPlaying;

    // EditorApplication.update körs hela tiden i editorn, även när man inte rör något,
    // till skillnad från Update som bara körs när scenen ändras.
    void EditorPreviewUpdate()
    {
        if (this == null) return;

        if (IsPreviewing)
        {
            Apply();
            ApplyEffect((float)EditorApplication.timeSinceStartup);
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            _wasPreviewing = true;
        }
        else if (_wasPreviewing)
        {
            _wasPreviewing = false;
            if (!Application.isPlaying) Apply();
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        }
    }
#else
    bool IsPreviewing => false;
#endif

#if UNITY_EDITOR
    // Spara aldrig ett "halvt" blinkvärde i scenen eller prefaben.
    void OnSceneSaving(UnityEngine.SceneManagement.Scene scene, string path)
    {
        if (gameObject.scene == scene) Apply();
    }

    void OnPrefabSaving(GameObject prefabRoot)
    {
        if (transform.IsChildOf(prefabRoot.transform)) Apply();
    }
#endif

    float EffectFactor(float t)
    {
        switch (effect)
        {
            case LightEffect.Blink:
                return Mathf.Repeat(t, 1f) < 0.5f ? 1f : 0f;
            case LightEffect.Pulse:
                return Mathf.Lerp(minIntensity, 1f, 0.5f + 0.5f * Mathf.Sin(t * 2f * Mathf.PI));
            case LightEffect.Flicker:
                return Mathf.Lerp(minIntensity, 1f, Mathf.PerlinNoise(t * 8f, _timeOffset));
            default:
                return 1f;
        }
    }

    /// <summary>För över inställningarna till Light-komponenten.</summary>
    public void Apply()
    {
        var l = Light;
        if (l == null) return;

        bool isSpot = l.type == LightType.Spot;
        float worldRange = WorldRange;
        l.hideFlags = showLightComponent ? HideFlags.None : HideFlags.HideInInspector;

        l.enabled = true;
        l.color = color;
        l.useColorTemperature = false;
        l.intensity = intensity;
        l.range = worldRange;
        if (isSpot) l.spotAngle = spotAngle;

        // "Important": alltid per-pixel-ljus, oavsett Pixel Light Count i Quality Settings.
        l.renderMode = LightRenderMode.ForcePixel;

        // Skuggor anpassade för mobil.
        l.shadows = castShadows ? (softShadows ? LightShadows.Soft : LightShadows.Hard) : LightShadows.None;
        l.shadowStrength = shadowStrength;
        // Punktljus renderar 6 skuggkartor (kubkarta) – håll dem små.
        l.shadowResolution = isSpot ? UnityEngine.Rendering.LightShadowResolution.Medium
                                    : UnityEngine.Rendering.LightShadowResolution.Low;
        // Bias är mycket känsligt i små dioramor: redan 0.01 kan ta bort en spotlights skugga helt.
        l.shadowBias = 0f;
        l.shadowNormalBias = 0.1f;
        // Dioramor är små: standardvärdet 0.1 m skulle klippa bort skuggor nära lampan.
        l.shadowNearPlane = Mathf.Clamp(worldRange * 0.01f, 0.001f, 0.1f);
    }
}
