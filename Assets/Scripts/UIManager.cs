using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Элементы UI")]
    [SerializeField] private TextMeshProUGUI questionText;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private Button[] answerButtons;

    private QuizManager quizManager;

    void Start()
    {
        quizManager = FindObjectOfType<QuizManager>();

        if (quizManager == null)
        {
            Debug.LogError("QuizManager не найден на сцене!");
            return;
        }

        if (answerButtons.Length != 4)
        {
            Debug.LogError("Должно быть ровно 4 кнопки ответов!");
            return;
        }

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int buttonIndex = i;
            answerButtons[i].onClick.AddListener(() => OnAnswerButtonClick(buttonIndex));
        }
    }

    public void DisplayQuestion(Question question, int currentNumber, int totalNumber)
    {
        if (question == null)
        {
            Debug.LogError("Вопрос пустой!");
            return;
        }

        questionText.text = question.questionText;

        progressText.text = $"Вопрос {currentNumber} из {totalNumber}";

        for (int i = 0; i < answerButtons.Length; i++)
        {
            TextMeshProUGUI buttonText = answerButtons[i].GetComponentInChildren<TextMeshProUGUI>();

            if (buttonText != null)
            {
                buttonText.text = question.answers[i];
            }

            answerButtons[i].gameObject.SetActive(true);
        }
    }

    private void OnAnswerButtonClick(int buttonIndex)
    {
        foreach (Button btn in answerButtons)
        {
            btn.interactable = false;
        }

        quizManager.CheckAnswer(buttonIndex);

        Invoke(nameof(EnableButtons), 0.5f);
    }

    private void EnableButtons()
    {
        foreach (Button btn in answerButtons)
        {
            btn.interactable = true;
        }
    }
}