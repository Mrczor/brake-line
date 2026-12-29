using UnityEngine;

// Oyuncu arabasının hissi: motor ve lastik sesi, fren lambası, öne eğilme, dönen tekerler, kamera açısı
public class CarFeel : MonoBehaviour
{
    public PlayerController player;
    public GameManager gameManager;
    public Camera cam;
    public CarLights lights;
    public AudioSource engineSource;
    public AudioSource skidSource;
    public Transform body;
    public Transform[] wheels;

    public float brakeTilt = 3f;      // Frende öne eğilme (derece)
    public float fovChange = 0.08f;   // Hızlanınca görüş açısının artışı
    public float engineVolume = 0.25f;
    public float skidVolume = 0.35f;

    private float baseFov;
    private float brakeAmount;
    private float tilt;

    void Start()
    {
        baseFov = cam.fieldOfView;
        engineSource.volume = 0f;
        skidSource.volume = 0f;
        engineSource.Play();
        skidSource.Play();
    }

    void Update()
    {
        bool playing = gameManager.IsPlaying;
        bool braking = playing && player.IsBraking;
        float speed01 = Mathf.InverseLerp(0f, player.hardMaxSpeed, player.CurrentSpeed);
        float dt = Time.unscaledDeltaTime;

        brakeAmount = Mathf.MoveTowards(brakeAmount, braking ? 1f : 0f, dt * 12f);
        lights.SetBrake(brakeAmount);

        // Ses
        float skid = braking ? Mathf.InverseLerp(0.2f, 0.7f, speed01) : 0f;
        engineSource.pitch = 0.6f + 1.1f * speed01;
        engineSource.volume = Mathf.MoveTowards(engineSource.volume, playing ? engineVolume : 0f, dt * 1.5f);
        skidSource.volume = Mathf.MoveTowards(skidSource.volume, skid * skidVolume, dt * 3f);

        // Frende öne, hızlanırken hafif geriye yaslan
        float targetTilt = braking ? brakeTilt * Mathf.Clamp01(speed01 * 2f) : -1f * (1f - speed01);
        tilt = Mathf.Lerp(tilt, playing ? targetTilt : 0f, 1f - Mathf.Exp(-10f * dt));
        body.localRotation = Quaternion.Euler(tilt, 0f, 0f);

        foreach (Transform wheel in wheels)
        {
            wheel.Rotate(player.CurrentSpeed * Time.deltaTime * 180f, 0f, 0f, Space.Self);
        }

        float targetFov = baseFov * (1f + fovChange * (speed01 - 0.85f));
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFov, 1f - Mathf.Exp(-5f * dt));
    }
}
