[System.Serializable]
public class Question
{
    public string questionText;
    public string[] answers;
    public int correctAnswerIndex;

    public Question(string text, string[] answers, int correctIndex)
    {
        this.questionText = text;
        this.answers = answers;
        this.correctAnswerIndex = correctIndex;
    }
}