using UnityEngine;
using UnityEngine.UI;

// Gidilen yola göre artan skor. Fren yapınca daha yavaş artar.
public class ScoreManager : MonoBehaviour
{
    public PlayerController player;
    public Text scoreText;
    public float pointsPerUnit = 0.1f; // Tam hızda saniyede 10 puan

    private float distance;
    private int bonus;
    private int shownScore = -1;

    public int Score => Mathf.FloorToInt(distance * pointsPerUnit) + bonus;

    public void AddBonus(int points) { bonus += points; }

    void Update()
    {
        distance += player.CurrentSpeed * Time.deltaTime;

        // Yazıyı sadece skor değişince güncelle
        if (Score != shownScore)
        {
            shownScore = Score;
            scoreText.text = shownScore.ToString();
        }
    }
}
