namespace QuizGameApp;

public class QuizGame
{
    public int CorrectAnswers { get; private set; }
    public int TotalQuestions { get; private set; }
    public int Score { get; private set; }

    private const int PointsPerCorrect = 10;

    public void AddCorrectAnswer()
    {
        CorrectAnswers++;
        TotalQuestions++;
        Score += PointsPerCorrect;
    }

    public void AddIncorrectAnswer()
    {
        TotalQuestions++;
    }

    public double Accuracy =>
        TotalQuestions == 0 ? 0 :
        (double)CorrectAnswers / TotalQuestions * 100;

    public void Restart()
    {
        CorrectAnswers = 0;
        TotalQuestions = 0;
        Score = 0;
    }
}
