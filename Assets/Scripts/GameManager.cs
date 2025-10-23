using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameManager : VanMonoBeha
{
    public Player player;
    public int score = 0;

    [Header("Button")]
    public GameObject playButton;
    public GameObject restartButton;
    public GameObject ExitButton;
    public GameObject Panel;

    [Header("ScoreText and Background")]
    public TextMeshProUGUI scoreText;
    public GameObject gameoverBackground;

    [Header("Audio")]
    public AudioSource audioSource;          // AudioSource chính ?? phát nh?c n?n
    public AudioClip backgroundMusic;        // Nh?c n?n
    public AudioClip gameOverSound;          // Âm khi game over

    protected override void Awake()
    {
        base.Awake();
        Application.targetFrameRate = 60;
        Pause();
        // Phát nh?c n?n khi b?t ??u (l?p l?i)
        audioSource.clip = backgroundMusic;
        audioSource.loop = true;
        audioSource.Play();
    }
    public void play()
    {
        score = 0;
        scoreText.text = score.ToString();
        playButton.SetActive(false);
        gameoverBackground.SetActive(false);
        Time.timeScale = 1f;
        player.enabled = true;

        // ??m b?o nh?c n?n ?ang phát
        if (!audioSource.isPlaying)
        {
            audioSource.clip = backgroundMusic;
            audioSource.loop = true;
            audioSource.Play();
        }
    }
    public void Pause()
    {
        Time.timeScale = 0;
        player.enabled = false;
    }
    public void IncreaseScore()
    {
        score++;
        scoreText.text = score.ToString();
    }
    public void GameOver()
    {
        this.playButton.SetActive(false);

        this.gameoverBackground.SetActive(true);
      
        this.Panel.SetActive(true);
        this.restartButton.SetActive(true);
        this.ExitButton.SetActive(true);
        Pause();
        audioSource.PlayOneShot(gameOverSound);
    }
    public void RestartGame()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); 
    }
    public void ExitGame()
    {
        Application.Quit();
    }
}
