using UnityEngine;
using UnityEngine.UI;

// Oyun dik ekran için yapıldı. Yatay ekranda görüntü yakınlaşmasın, yazılar üst üste binmesin.
[DefaultExecutionOrder(-20)]
public class ScreenFit : MonoBehaviour
{
    public Camera cam;
    public CanvasScaler scaler;
    public Vector2 portraitSize = new Vector2(1920f, 1080f);
    public Vector2 landscapeSize = new Vector2(3400f, 1900f); // Büyüdükçe yazılar küçülür
    public float portraitAspect = 9f / 16f;

    private float shownAspect = -1f;
    private float baseSensorX;

    void Awake() { baseSensorX = cam.sensorSize.x; }

    void LateUpdate()
    {
        if (Mathf.Approximately(cam.aspect, shownAspect)) return;
        shownAspect = cam.aspect;
        scaler.referenceResolution = shownAspect > 1f ? landscapeSize : portraitSize;

        // Kamera genişliği sabit tutuyor. Ekran genişledikçe algılayıcıyı da genişlet ki yükseklik çok daralmasın.
        Vector2 sensor = cam.sensorSize;
        float focal = cam.focalLength;
        cam.sensorSize = new Vector2(baseSensorX * Mathf.Max(1f, 0.7f * shownAspect / portraitAspect), sensor.y);
        cam.focalLength = focal;
    }
}
