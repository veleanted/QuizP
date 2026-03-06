using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuizManager : MonoBehaviour
{
    [Header("Настройки теста")]
    [SerializeField] private List<Question> allQuestions;
    [SerializeField] private int questionsPerRound = 10;
    [SerializeField] private bool shuffleQuestions = true;

    [Header("Ссылки на UI")]
    [SerializeField] private UIManager uiManager;

    private List<Question> roundQuestions;
    private int currentQuestionIndex = 0;
    private int correctAnswersCount = 0;
    private int totalQuestionsInRound;

    void Start()
    {
        if (allQuestions.Count == 0)
        {
            Debug.LogError("Нет вопросов! Заполни список allQuestions в инспекторе.");
            return;
        }

        if (questionsPerRound > allQuestions.Count)
        {
            Debug.LogWarning($"Запрошено {questionsPerRound} вопросов, но в базе только {allQuestions.Count}. Будет использовано {allQuestions.Count} вопросов.");
            questionsPerRound = allQuestions.Count;
        }

        PrepareRoundQuestions();

        DisplayNextQuestion();
    }

    private void PrepareRoundQuestions()
    {
        List<Question> tempList = new List<Question>(allQuestions);

        if (shuffleQuestions)
        {
            ShuffleList(tempList);
        }

        roundQuestions = new List<Question>();
        for (int i = 0; i < questionsPerRound; i++)
        {
            roundQuestions.Add(tempList[i]);
        }

        totalQuestionsInRound = roundQuestions.Count;

        Debug.Log($"Подготовлено {totalQuestionsInRound} вопросов для раунда из {allQuestions.Count} доступных");
    }

    private void ShuffleList(List<Question> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            Question temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    public void DisplayNextQuestion()
    {
        if (currentQuestionIndex < totalQuestionsInRound)
        {
            Question currentQuestion = roundQuestions[currentQuestionIndex];
            uiManager.DisplayQuestion(
                currentQuestion,
                currentQuestionIndex + 1,
                totalQuestionsInRound
            );
        }
        else
        {
            GameOver();
        }
    }

    public void CheckAnswer(int selectedAnswerIndex)
    {
        Question currentQuestion = roundQuestions[currentQuestionIndex];

        if (selectedAnswerIndex == currentQuestion.correctAnswerIndex)
        {
            correctAnswersCount++;
            Debug.Log($"Правильно! Счет: {correctAnswersCount}/{totalQuestionsInRound}");
        }
        else
        {
            Debug.Log($"Неправильно. Правильный ответ: {currentQuestion.answers[currentQuestion.correctAnswerIndex]}");
        }

        currentQuestionIndex++;
        DisplayNextQuestion();
    }

    private void GameOver()
    {
        Debug.Log($"Тест завершен! Правильных ответов: {correctAnswersCount}/{totalQuestionsInRound}");

        PlayerPrefs.SetInt("LastScore", correctAnswersCount);

        int bestScore = PlayerPrefs.GetInt("BestScore", 0);
        if (correctAnswersCount > bestScore)
        {
            PlayerPrefs.SetInt("BestScore", correctAnswersCount);
            Debug.Log("Новый рекорд!");
        }

        PlayerPrefs.Save();
        SceneManager.LoadScene("Results");
    }

    public void RestartWithNewQuestions()
    {
        currentQuestionIndex = 0;
        correctAnswersCount = 0;
        PrepareRoundQuestions();
        DisplayNextQuestion();
    }
}