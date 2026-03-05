using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    public TMP_Text bestScoreText;

    void Start()
    {
        int bestScore = PlayerPrefs.GetInt("BestScore", 0);
        bestScoreText.text = $"Лучший результат: {bestScore}/10";
    }

    public void StartQuiz()
    {
        SceneManager.LoadScene("Quiz");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}