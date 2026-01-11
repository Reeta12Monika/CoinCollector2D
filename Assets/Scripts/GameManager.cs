using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public Text scoreText;
    public TMP_Text winText;

    int score = 0;
    int totalCoins;
    bool gameWon = false;

    void Awake()
    {
        if (instance == null)
            instance = this;
    }

    void Start()
    {
        totalCoins = GameObject.FindGameObjectsWithTag("Coin").Length;

        scoreText.text = "Score: 0";
        winText.gameObject.SetActive(false);
    }

    public void AddScore()
    {
        if (gameWon) return;

        score++;
        scoreText.text = "Score: " + score;

        if (score == totalCoins)
        {
            WinGame();
        }
    }

    void WinGame()
    {
        gameWon = true;
        winText.gameObject.SetActive(true);
        winText.text = "YOU WIN!";

        Invoke(nameof(Restart), 5f);
    }

    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
