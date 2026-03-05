using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ResultController : MonoBehaviour
{
    public TMP_Text resultText;
    public TMP_Text percentText;

    void Start()
    {
        int score = PlayerPrefs.GetInt("LastScore", 0);
        int bestScore = PlayerPrefs.GetInt("BestScore", 0);

        if (score > bestScore)
        {
            PlayerPrefs.SetInt("BestScore", score);
        }

        resultText.text = $"Правильных ответов: {score} из 10";

        float percent = (score / 10f) * 100f;
        percentText.text = $"Процент: {percent}%";
    }

    public void RestartQuiz()
    {
        SceneManager.LoadScene("Quiz");
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}