namespace QuizBattle2.Console;

public class QuizUtils
{
    private static List<Question> _questions = new();
    private static int _currentIndex = 0;
    private static int _score = 0;
    public static bool IsCompleted()
    {
        return _currentIndex >= _questions.Count;
    }

    public static void DisplayQuestion()
    {
        var question = _questions[_currentIndex];
        
        System.Console.WriteLine();
        System.Console.WriteLine(question.Text);

        foreach (var choice in question.Choices)
        {
            System.Console.WriteLine($"{choice.Code}: {choice.Text}");
        }
    }

    public static int GetAnswer()
    {
        throw new NotImplementedException();
    }

    public static void CheckAnswer(int answer)
    {
        throw new NotImplementedException();
    }

    public static void WriteStatus()
    {
        throw new NotImplementedException();
    }

    public static void SeedQuestions()
    {
        Choice[] choices = {
            new Choice("Två ben","Q1.1", "Två ben"),
            new Choice("Tre ben","Q1.2", "Tre ben"),
            new Choice("Fyra ben","Q1.3","Fyra ben")
        };
        _questions.Add(
            new Question("Hur många ben har en Hunden",
                choices,"Q1.3"
                ));
    }
}