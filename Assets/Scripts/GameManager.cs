using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private Frogger frogger;
    private Home[] homes;
    private int score;
    private int lives;
    private int time;
    private bool isPaused = false;

    public GameObject gameOverMenu;
    public GameObject youWinMenu;
    public GameObject pauseMenu;
    public GameObject backButton;     // <- Tambahan: tombol back universal

    public Text scoreText;
    public Text livesText;
    public Text timerText;
    public GameObject pressText;

    private void Awake()
    {
        homes = FindObjectsOfType<Home>();
        frogger = FindObjectOfType<Frogger>();
    }

    private void Start()
    {
        Time.timeScale = 1f;

        pauseMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        youWinMenu.SetActive(false);
        pressText.SetActive(false);
        backButton.SetActive(false); // pastikan off saat awal

        NewGame();
    }

    private void Update()
    {
        if (isPaused && (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S)
            || Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D)
            || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow)
            || Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow)))
        {
            ResumeGame();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    private void NewGame()
    {
        gameOverMenu.SetActive(false);
        youWinMenu.SetActive(false);
        pauseMenu.SetActive(false);
        backButton.SetActive(false);
        pressText.SetActive(false);

        SetScore(0);
        SetLives(3);
        NewLevel();
    }

    private void NewLevel()
    {
        for (int i = 0; i < homes.Length; i++) {
            homes[i].enabled = false;
        }

        Respawn();
    }

    private void Respawn()
    {
        frogger.Respawn();

        StopAllCoroutines();
        StartCoroutine(Timer(30));
    }

    private IEnumerator Timer(int duration)
    {
        time = duration;
        timerText.text = time.ToString();

        while (time > 0)
        {
            yield return new WaitForSeconds(1);
            time--;
            timerText.text = time.ToString();
        }

        frogger.Death();
    }

    public void Died()
    {
        SetLives(lives - 1);
        if (lives > 0)
        {
            Invoke(nameof(Respawn), 0.5f);
        }
        else
        {
            GameOver();
        }
    }

    public void GameOver()
    {
        frogger.gameObject.SetActive(false);
        gameOverMenu.SetActive(true);
        pressText.SetActive(true);
        backButton.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(CheckForPlayAgain());
    }

    private IEnumerator CheckForPlayAgain()
    {
        EventSystem.current.SetSelectedGameObject(null);
        bool playAgain = false;

        while (!playAgain)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                playAgain = true;
            }
            yield return null;
        }

        NewGame();
    }

    public void AdvancedRow()
    {
        SetScore(score + 10);
    }

    public void HomeOccupied()
    {
        frogger.gameObject.SetActive(false);

        int bonusPoints = time * 20;
        SetScore(score + bonusPoints + 50);

        if (Cleared())
        {
            SetScore(score + 1000);
            ShowYouWin();
        }
        else
        {
            Respawn();
        }
    }

    private bool Cleared()
    {
        for (int i = 0; i < homes.Length; i++)
        {
            if (!homes[i].enabled)
            {
                return false;
            }
        }
        return true;
    }

    private void SetScore(int score)
    {
        this.score = score;
        scoreText.text = score.ToString();
    }

    private void SetLives(int lives)
    {
        this.lives = lives;
        livesText.text = lives.ToString();
    }

    private void ShowYouWin()
    {
        frogger.gameObject.SetActive(false);
        youWinMenu.SetActive(true);
        pressText.SetActive(true);
        backButton.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(WaitForWinRestart());
    }

    private IEnumerator WaitForWinRestart()
    {
        EventSystem.current.SetSelectedGameObject(null);
        bool restart = false;

        while (!restart)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                restart = true;
            }
            yield return null;
        }

        NewGame();
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f;
            pauseMenu.SetActive(true);
            pressText.SetActive(true);
            backButton.SetActive(true);
        }
        else
        {
            Time.timeScale = 1f;
            pauseMenu.SetActive(false);
            pressText.SetActive(false);
            backButton.SetActive(false);
        }
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        pauseMenu.SetActive(false);
        pressText.SetActive(false);
        backButton.SetActive(false);
    }

    public void Back()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}