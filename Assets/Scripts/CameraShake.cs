using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public Vector3 BasePosition { get; set; } // Sarsıntı bunun üstüne eklenir

    private float duration = 1f;
    private float strength;
    private float timeLeft;

    void Awake() { BasePosition = transform.localPosition; }

    public void Shake(float shakeStrength, float seconds)
    {
        strength = shakeStrength;
        duration = seconds;
        timeLeft = seconds;
    }

    void LateUpdate()
    {
        // unscaled: ağır çekimde de normal hızda sarsılsın
        timeLeft = Mathf.Max(0f, timeLeft - Time.unscaledDeltaTime);
        Vector2 offset = Random.insideUnitCircle * (strength * timeLeft / duration);
        transform.localPosition = BasePosition + new Vector3(offset.x, offset.y, 0f);
    }
}
