using UnityEngine;
using UnityEngine.UI;

// Ekranın altındaki hız göstergesi. Frende kırmızıya döner.
public class SpeedDisplay : MonoBehaviour
{
    public PlayerController player;
    public GameManager gameManager;
    public Text speedText;
    public Text unitText;
    public float kmhPerUnit = 1.7f;
    public Color normalColor = Color.white;
    public Color brakeColor = new Color(1f, 0.25f, 0.2f);

    private int shown = -1;

    void Update()
    {
        speedText.enabled = unitText.enabled = gameManager.IsPlaying;
        int speed = Mathf.RoundToInt(player.CurrentSpeed * kmhPerUnit);
        if (speed != shown)
        {
            shown = speed;
            speedText.text = speed.ToString();
        }
        speedText.color = Color.Lerp(speedText.color, player.IsBraking ? brakeColor : normalColor, 12f * Time.unscaledDeltaTime);
    }
}
