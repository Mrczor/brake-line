using UnityEngine;

// Menüde stüdyodaki arabayı önden gösterir. Oyun başlayınca arabanın yanından arkasına süzülür.
[DefaultExecutionOrder(-10)] // Sarsıntıdan (CameraShake) önce yerini alsın
public class MenuCamera : MonoBehaviour
{
    public GameManager gameManager;
    public CameraShake shake;

    public float menuAngle = -38f;      // 0 = tam önden, eksi = soldan
    public float menuDistance = 8.6f;
    public float menuHeight = 1.35f;
    public Vector3 lookAt = new Vector3(0f, 0.8f, 0f);

    [Header("Oyuna geçiş")]
    public float startAngle = -146f;
    public float startDistance = 8f;
    public float startHeight = 1.5f;
    public float travelSeconds = 1.3f;

    private Vector3 gamePosition;
    private Quaternion gameRotation;
    private float travel;               // 0 = menü, 1 = oyun

    void Awake()
    {
        gamePosition = transform.localPosition;
        gameRotation = transform.localRotation;
    }

    public void SkipToGame() { travel = 1f; }

    void LateUpdate()
    {
        if (gameManager.IsPlaying) travel = Mathf.MoveTowards(travel, 1f, Time.unscaledDeltaTime / travelSeconds);
        float t = Mathf.SmoothStep(0f, 1f, travel);

        // Arabanın içinden geçmemek için açı, uzaklık ve yükseklik ayrı ayrı değişir
        bool menu = !gameManager.IsPlaying && travel <= 0f;
        float sway = Mathf.Sin(Time.unscaledTime * 0.3f) * 10f;
        float angle = (menu ? menuAngle + sway : Mathf.Lerp(startAngle, -180f, t)) * Mathf.Deg2Rad;
        float distance = menu ? menuDistance : Mathf.Lerp(startDistance, -gamePosition.z, t);
        float height = menu ? menuHeight : Mathf.Lerp(startHeight, gamePosition.y, t);
        Vector3 position = new Vector3(Mathf.Sin(angle) * distance, height, Mathf.Cos(angle) * distance);

        shake.BasePosition = position;
        transform.localPosition = position;
        Quaternion look = Quaternion.LookRotation(lookAt - position);
        transform.localRotation = Quaternion.Slerp(look, gameRotation, Mathf.InverseLerp(0.5f, 1f, t));
    }
}
