namespace QuizBattle2.Domain;

public class Choice
{
    public Choice(string text, string code, string option)
    {
        Text = text;
        Code = code;
        Option = option;
    }
    
    public string Text { get; }
    public string Code { get; }
    public string Option { get; }
}