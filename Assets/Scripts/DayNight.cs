using UnityEngine;

// Skor arttıkça gündüz, gün batımı, gece ve şafak. Sonra başa döner.
public class DayNight : MonoBehaviour
{
    [System.Serializable]
    public struct Phase
    {
        public string name;
        public int score;         // Bu görünüme hangi skorda ulaşılsın
        public Color skyTop;
        public Color horizon;
        public Color sun;
        public float sunIntensity;
        public Color ambient;
        [Range(0f, 1f)] public float night;
    }

    public Texture2D noiseTexture; // Bulut, çimen ve beton deseni (WLNoise.cginc)
    public ScoreManager score;
    public Light sunLight;
    public Light[] headlights;
    public float headlightIntensity = 1.7f;
    public int cycleScore = 700;  // Bir tam gün kaç puan
    public Phase[] phases;        // Skora göre sıralı, ilki 0

    private static readonly int SkyTopId = Shader.PropertyToID("_WLSkyTop");
    private static readonly int HorizonId = Shader.PropertyToID("_WLHorizon");
    private static readonly int NightId = Shader.PropertyToID("_WLNight");
    private static readonly int NoiseId = Shader.PropertyToID("_WLNoise");
    private float shownScore;

    void Awake() { Shader.SetGlobalTexture(NoiseId, noiseTexture); }
    void Start() { Apply(0f); }

    void Update()
    {
        // Bonus gelince ışık birden atlamasın
        shownScore = Mathf.MoveTowards(shownScore, score.Score, 40f * Time.deltaTime);
        Apply(shownScore % cycleScore);
    }

    void Apply(float s)
    {
        int i = phases.Length - 1;
        while (i > 0 && phases[i].score > s) i--;
        Phase a = phases[i];
        Phase b = phases[(i + 1) % phases.Length];
        float end = i + 1 < phases.Length ? b.score : cycleScore;
        float t = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a.score, end, s));

        Color horizon = Color.Lerp(a.horizon, b.horizon, t);
        float night = Mathf.Lerp(a.night, b.night, t);
        Shader.SetGlobalColor(SkyTopId, Color.Lerp(a.skyTop, b.skyTop, t));
        Shader.SetGlobalColor(HorizonId, horizon);
        Shader.SetGlobalFloat(NightId, night);

        RenderSettings.fogColor = horizon;
        RenderSettings.ambientLight = Color.Lerp(a.ambient, b.ambient, t);
        sunLight.color = Color.Lerp(a.sun, b.sun, t);
        sunLight.intensity = Mathf.Lerp(a.sunIntensity, b.sunIntensity, t);
        foreach (Light l in headlights) l.intensity = headlightIntensity * night;
    }
}
