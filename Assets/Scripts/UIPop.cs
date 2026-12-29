using UnityEngine;

// Açılınca büyüyerek gelen, istenirse hafifçe nabız atan arayüz parçası
public class UIPop : MonoBehaviour
{
    public float delay;
    public float seconds = 0.35f;
    public float pulse;     // 0 = nabız yok

    private float time;

    void OnEnable()
    {
        time = -delay;
        transform.localScale = Vector3.zero;
    }

    void Update()
    {
        time += Mathf.Min(Time.unscaledDeltaTime, 0.05f); // Oyun durmuşken de çalışır
        float t = Mathf.Clamp01(time / seconds) - 1f;
        float scale = 1f + 2.7f * t * t * t + 1.7f * t * t; // Hafif taşıp yerine oturur
        if (time > seconds) scale += Mathf.Sin((time - seconds) * 3.5f) * pulse;
        transform.localScale = Vector3.one * Mathf.Max(0f, scale);
    }
}
