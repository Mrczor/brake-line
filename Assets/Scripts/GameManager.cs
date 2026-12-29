using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menü, oyun ve kaybetme ekranı arasındaki geçişler
public class GameManager : MonoBehaviour
{
    const string HighScoreKey = "HighScore";

    public ScoreManager score;
    public GameObject menuPanel;
    public GameObject gameOverPanel;
    public Text menuBestText;
    public Text finalScoreText;
    public Text finalBestText;
    public MenuCamera menuCamera;
    public float countSeconds = 0.8f;   // Son skor kaç saniyede sayılsın

    [Header("Çarpma efekti")]
    public CameraShake cameraShake;
    public AudioSource audioSource;
    public AudioClip crashSound;
    public float slowMotionSeconds = 1.2f;
    public float slowMotionScale = 0.2f;

    // Sahne yeniden yüklenince menüyü atlamak için ("Play Again")
    private static bool skipMenu;
    private bool playing;

    public bool IsPlaying => playing;

    void Start()
    {
        menuBestText.text = "BEST " + PlayerPrefs.GetInt(HighScoreKey, 0);
        gameOverPanel.SetActive(false);

        if (skipMenu)
        {
            skipMenu = false;
            menuCamera.SkipToGame();
            Play();
        }
        else
        {
            Time.timeScale = 0f; // Menüde oyun durur
            menuPanel.SetActive(true);
            score.scoreText.gameObject.SetActive(false);
        }
    }

    public void Play()
    {
        playing = true;
        Time.timeScale = 1f;
        menuPanel.SetActive(false);
        score.scoreText.gameObject.SetActive(true);
    }

    public void GameOver()
    {
        if (!playing) return; // Aynı anda iki arabaya çarpınca bir kez çalışsın
        playing = false;
        score.enabled = false; // Skor çarpma anında donar
        StartCoroutine(CrashThenShowPanel());
    }

    IEnumerator CrashThenShowPanel()
    {
        audioSource.pitch = 1f;
        audioSource.PlayOneShot(crashSound);
        cameraShake.Shake(0.6f, 0.5f);
        Time.timeScale = slowMotionScale;
        yield return new WaitForSecondsRealtime(slowMotionSeconds);
        Time.timeScale = 0f;

        int finalScore = score.Score;
        int best = PlayerPrefs.GetInt(HighScoreKey, 0);
        bool newBest = finalScore > best;
        if (newBest)
        {
            best = finalScore;
            PlayerPrefs.SetInt(HighScoreKey, best);
            PlayerPrefs.Save();
        }

        finalScoreText.text = "0";
        finalBestText.text = "";
        score.scoreText.gameObject.SetActive(false);
        gameOverPanel.SetActive(true);

        // Skor sıfırdan sayarak gelsin
        for (float t = 0f; t < countSeconds; t += Time.unscaledDeltaTime)
        {
            float k = 1f - Mathf.Pow(1f - t / countSeconds, 3f);
            finalScoreText.text = Mathf.RoundToInt(finalScore * k).ToString();
            yield return null;
        }
        finalScoreText.text = finalScore.ToString();
        finalBestText.text = newBest ? "NEW BEST!" : "BEST " + best;
    }

    public void PlayAgain()
    {
        skipMenu = true;
        ReloadScene();
    }

    public void GoToMenu()
    {
        ReloadScene();
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
