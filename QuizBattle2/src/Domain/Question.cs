namespace QuizBattle2.Domain;

public class Question
{
    public Question(string text, Choice[] choices, string correctAnswerCode)
    {
        Text = text;
        Choices = choices.ToList();
        CorrectAnswerCode = correctAnswerCode;
    }

    public string Text { get; }
    public List<Choice> Choices { get; }
    public string CorrectAnswerCode { get; }
}