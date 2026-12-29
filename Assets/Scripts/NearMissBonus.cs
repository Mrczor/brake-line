using UnityEngine;
using UnityEngine.UI;

// Arabaların kıl payı yanından geçince bonus puan verir. Üst üste yapınca katlanır.
public class NearMissBonus : MonoBehaviour
{
    public GameManager gameManager;
    public ScoreManager score;
    public BoxCollider player;
    public Text popupText;
    public CameraShake cameraShake;
    public AudioSource audioSource;
    public AudioClip hornSound;

    public float maxGap = 2f;        // Bu kadar yakından geçince bonus
    public int points = 10;
    public int maxCombo = 5;
    public float comboSeconds = 3f;  // Bu süre içinde tekrar yaparsan katlanır
    public float popupSeconds = 0.8f;

    private int combo;
    private float lastTime = -100f;
    private float popupLeft;

    void Start() { SetPopupAlpha(0f); }

    // Arabalar Update içinde hareket ettiği için LateUpdate
    void LateUpdate()
    {
        if (gameManager.IsPlaying)
        {
            foreach (CarsMove car in CarsMove.Active)
            {
                if (car.CheckNearMiss(player, maxGap)) GiveBonus();
            }
        }

        popupLeft = Mathf.Max(0f, popupLeft - Time.unscaledDeltaTime);
        float k = popupLeft / popupSeconds;
        SetPopupAlpha(gameManager.IsPlaying ? k : 0f);
        popupText.transform.localScale = Vector3.one * (1f + 0.4f * k * k);
    }

    void GiveBonus()
    {
        combo = Time.time - lastTime <= comboSeconds ? Mathf.Min(combo + 1, maxCombo) : 1;
        lastTime = Time.time;

        Give(combo > 1 ? "CLOSE! x" + combo : "CLOSE!", points * combo);

        cameraShake.Shake(0.12f, 0.2f);
        audioSource.pitch = 1f + 0.08f * (combo - 1); // Kombo arttıkça korna incelir
        audioSource.PlayOneShot(hornSound, 0.6f);
    }

    // Puan ver ve yazısını göster (tren de kullanıyor)
    public void Give(string label, int bonus)
    {
        score.AddBonus(bonus);
        popupText.text = label + "  +" + bonus;
        popupLeft = popupSeconds;
    }

    void SetPopupAlpha(float a)
    {
        Color c = popupText.color;
        c.a = a;
        popupText.color = c;
    }
}
