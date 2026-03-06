using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    [Header("Кнопки")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button recordsButton;
    [SerializeField] private Button exitButton;

    [Header("Текст рекорда")]
    [SerializeField] private TextMeshProUGUI bestScoreText;

    [Header("Панель рекордов (опционально)")]
    [SerializeField] private GameObject recordsPanel;

    void Start()
    {
        if (startButton != null)
            startButton.onClick.AddListener(StartQuiz);

        if (recordsButton != null)
            recordsButton.onClick.AddListener(ShowRecords);

        if (exitButton != null)
            exitButton.onClick.AddListener(ExitGame);

        int bestScore = PlayerPrefs.GetInt("BestScore", 0);
        if (bestScoreText != null)
        {
            bestScoreText.text = $"Лучший результат: {bestScore}/10";
        }

        if (recordsPanel != null)
        {
            recordsPanel.SetActive(false);
        }
    }

    void StartQuiz()
    {
        SceneManager.LoadScene("Quiz");
    }

    void ShowRecords()
    {
        if (recordsPanel != null)
        {
            recordsPanel.SetActive(true);

            TextMeshProUGUI panelText = recordsPanel.GetComponentInChildren<TextMeshProUGUI>();
            if (panelText != null)
            {
                int bestScore = PlayerPrefs.GetInt("BestScore", 0);
                panelText.text = $"Лучший результат: {bestScore}/10";
            }
        }
        else
        {
            Debug.Log("Таблица рекордов: " + PlayerPrefs.GetInt("BestScore", 0) + "/10");
        }
    }

    void ExitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void HideRecordsPanel()
    {
        if (recordsPanel != null)
        {
            recordsPanel.SetActive(false);
        }
    }
}