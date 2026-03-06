using System;

[Serializable]
public class Question
{
    public string questionText;
    public string[] answers = new string[4];
    public int correctAnswerIndex;

    public Question(string text, string ans0, string ans1, string ans2, string ans3, int correct)
    {
        questionText = text;
        answers[0] = ans0;
        answers[1] = ans1;
        answers[2] = ans2;
        answers[3] = ans3;
        correctAnswerIndex = correct;
    }
}