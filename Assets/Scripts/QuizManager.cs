using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class QuizManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text questionText;
    public TMP_Text progressText;
    public Button[] answerButtons;

    private List<Question> questions = new List<Question>();
    private int currentQuestionIndex = 0;
    private int score = 0;

    void Start()
    {
        CreateQuestions();
        ShuffleQuestions();
        ShowQuestion();
    }

    void CreateQuestions()
    {
        questions.Add(new Question("Какая планета ближе всего к Солнцу?",
            new string[] { "Венера", "Марс", "Меркурий", "Юпитер" }, 2));

        questions.Add(new Question("Самая большая планета?",
            new string[] { "Земля", "Юпитер", "Сатурн", "Нептун" }, 1));

        questions.Add(new Question("Естественный спутник Земли?",
            new string[] { "Фобос", "Луна", "Европа", "Титан" }, 1));

        questions.Add(new Question("Красная планета?",
            new string[] { "Марс", "Венера", "Сатурн", "Плутон" }, 0));

        questions.Add(new Question("Первая женщина в космосе?",
            new string[] { "Салли Райд", "Валентина Терешкова", "Анна Фишер", "Елена Кондакова" }, 1));

        questions.Add(new Question("Самая горячая планета?",
            new string[] { "Меркурий", "Марс", "Венера", "Юпитер" }, 2));

        questions.Add(new Question("Галактика Земли?",
            new string[] { "Андромеда", "Млечный Путь", "Сомбреро", "Туманность Ориона" }, 1));

        questions.Add(new Question("Первый человек в космосе?",
            new string[] { "Нил Армстронг", "Юрий Гагарин", "Алексей Леонов", "Герман Титов" }, 1));

        questions.Add(new Question("Газовый гигант?",
            new string[] { "Марс", "Земля", "Юпитер", "Меркурий" }, 2));

        questions.Add(new Question("Сколько планет в Солнечной системе?",
            new string[] { "7", "8", "9", "10" }, 1));
    }

    void ShuffleQuestions()
    {
        for (int i = 0; i < questions.Count; i++)
        {
            Question temp = questions[i];
            int randomIndex = Random.Range(i, questions.Count);
            questions[i] = questions[randomIndex];
            questions[randomIndex] = temp;
        }
    }

    void ShowQuestion()
    {
        Question q = questions[currentQuestionIndex];
        questionText.text = q.questionText;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            TMP_Text buttonText = answerButtons[i].GetComponentInChildren<TMP_Text>();
            buttonText.text = q.answers[i];

            int index = i;
            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].onClick.AddListener(() => CheckAnswer(index));
        }

        progressText.text = $"Вопрос {currentQuestionIndex + 1}/10";
    }

    void CheckAnswer(int index)
    {
        if (index == questions[currentQuestionIndex].correctAnswerIndex)
        {
            score++;
        }

        currentQuestionIndex++;
        if (currentQuestionIndex < questions.Count)
        {
            ShowQuestion();
        }
        else
        {
            PlayerPrefs.SetInt("LastScore", score);
            SceneManager.LoadScene("Result");
        }
    }
}