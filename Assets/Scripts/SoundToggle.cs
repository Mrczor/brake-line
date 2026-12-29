using UnityEngine;
using UnityEngine.UI;

// Ses açma kapama düğmesi. Seçim kaydedilir.
public class SoundToggle : MonoBehaviour
{
    const string MutedKey = "Muted";

    public Image icon;
    public Sprite onSprite;
    public Sprite offSprite;

    void Start() { Apply(PlayerPrefs.GetInt(MutedKey, 0) == 1); }

    public void Toggle()
    {
        bool muted = PlayerPrefs.GetInt(MutedKey, 0) == 0;
        PlayerPrefs.SetInt(MutedKey, muted ? 1 : 0);
        PlayerPrefs.Save();
        Apply(muted);
    }

    void Apply(bool muted)
    {
        AudioListener.volume = muted ? 0f : 1f;
        icon.sprite = muted ? offSprite : onSprite;
    }
}
