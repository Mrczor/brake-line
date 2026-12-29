using UnityEngine;
using UnityEngine.UI;

// Menüde arabayı karanlık bir fotoğraf stüdyosunda gösterir. Oyun başlayınca kapanır, görüntü siyahtan açılır.
[DefaultExecutionOrder(50)] // DayNight'tan sonra, ışığı stüdyo belirlesin
public class MenuStudio : MonoBehaviour
{
    const int StudioLayer = 30;
    const int UILayer = 5;

    public GameManager gameManager;
    public Camera cam;
    public Light sunLight;
    public GameObject carModel;        // Oyuncunun arabası
    public Material floorMaterial;
    public Material wallMaterial;      // Gökyüzü yerine geçer
    public Material gameSky;
    public Mesh quadMesh;
    public Image fade;                 // Tam ekran siyah
    public float floorY = 0.25f;
    public float fadeSeconds = 0.6f;

    private static readonly int StudioId = Shader.PropertyToID("_WLStudio");
    private static readonly int NightId = Shader.PropertyToID("_WLNight");
    private static readonly int MirrorId = Shader.PropertyToID("_Mirror");
    private GameObject studio;
    private int gameMask;
    private Quaternion sunRotation;
    private float fadeLeft;

    void Awake()
    {
        gameMask = cam.cullingMask;
        sunRotation = sunLight.transform.rotation;
        fade.enabled = true;
        fadeLeft = fadeSeconds;

        studio = new GameObject("Studio");
        Quad("Floor", floorMaterial, new Vector3(0f, floorY, 0f), Quaternion.Euler(90f, 0f, 0f), 60f);

        // Zeminin altındaki ters kopya, parlak zeminde yansıma gibi görünür
        GameObject mirror = Instantiate(carModel, studio.transform);
        mirror.name = "Reflection";
        mirror.transform.localPosition = new Vector3(0f, floorY, 0f);
        mirror.transform.localScale = new Vector3(1f, -1f, 1f);
        MaterialPropertyBlock block = new MaterialPropertyBlock();
        block.SetFloat(MirrorId, 1f);
        foreach (MeshRenderer r in mirror.GetComponentsInChildren<MeshRenderer>())
        {
            r.SetPropertyBlock(block);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        SetLayer(studio.transform);
        SetLayer(carModel.transform);
    }

    void Quad(string partName, Material material, Vector3 position, Quaternion rotation, float size)
    {
        GameObject part = new GameObject(partName);
        part.transform.SetParent(studio.transform, false);
        part.transform.localPosition = position;
        part.transform.localRotation = rotation;
        part.transform.localScale = new Vector3(size, size, 1f);
        part.AddComponent<MeshFilter>().sharedMesh = quadMesh;
        part.AddComponent<MeshRenderer>().sharedMaterial = material;
    }

    void SetLayer(Transform root)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = StudioLayer;
    }

    void LateUpdate()
    {
        fadeLeft = Mathf.Max(0f, fadeLeft - Mathf.Min(Time.unscaledDeltaTime, 0.05f));
        fade.color = new Color(0f, 0f, 0f, Mathf.SmoothStep(0f, 1f, fadeLeft / fadeSeconds));
        fade.enabled = fadeLeft > 0f;

        if (studio == null) return;
        if (gameManager.IsPlaying) Close();
        else Light();
    }

    void Light()
    {
        cam.cullingMask = (1 << StudioLayer) | (1 << UILayer);
        RenderSettings.skybox = wallMaterial;
        RenderSettings.fog = false;
        RenderSettings.ambientLight = new Color(0.10f, 0.11f, 0.13f);
        sunLight.color = new Color(1f, 0.97f, 0.93f);
        sunLight.intensity = 0.55f;
        sunLight.transform.rotation = Quaternion.Euler(58f, 140f, 0f);
        Shader.SetGlobalFloat(StudioId, 1f);
        Shader.SetGlobalFloat(NightId, 0.8f); // Farlar ve stoplar yansın
    }

    void Close()
    {
        Destroy(studio);
        studio = null;
        fadeLeft = fadeSeconds;
        fade.color = Color.black;
        fade.enabled = true;
        cam.cullingMask = gameMask;
        RenderSettings.skybox = gameSky;
        RenderSettings.fog = true;
        sunLight.transform.rotation = sunRotation;
        Shader.SetGlobalFloat(StudioId, 0f);
    }

    void OnDestroy() { Shader.SetGlobalFloat(StudioId, 0f); }
}
