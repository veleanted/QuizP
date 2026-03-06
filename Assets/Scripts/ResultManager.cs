using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class ResultManager : MonoBehaviour
{
    [Header("Тексты")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI bestScoreText;

    [Header("Кнопки")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    void Start()
    {
        int lastScore = PlayerPrefs.GetInt("LastScore", 0);
        int totalQuestions = 10;

        if (scoreText != null)
        {
            scoreText.text = $"Правильных ответов: {lastScore} из {totalQuestions}";

            float percentage = (float)lastScore / totalQuestions * 100f;
            string grade = GetGrade(percentage);
            scoreText.text += $"\nОценка: {grade}";
        }

        int bestScore = PlayerPrefs.GetInt("BestScore", 0);
        if (bestScoreText != null)
        {
            if (lastScore >= bestScore && lastScore > 0)
            {
                bestScoreText.text = $"НОВЫЙ РЕКОРД! ({bestScore}/10)";
                bestScoreText.color = Color.green;
            }
            else
            {
                bestScoreText.text = $"Лучший результат: {bestScore}/10";
            }
        }

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartQuiz);

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(GoToMainMenu);
    }

    private string GetGrade(float percentage)
    {
        if (percentage >= 90) return "Отлично (5)";
        if (percentage >= 75) return "Хорошо (4)";
        if (percentage >= 60) return "Удовлетворительно (3)";
        return "Попробуйте еще раз (2)";
    }

    void RestartQuiz()
    {
        SceneManager.LoadScene("Quiz");
    }

    void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}