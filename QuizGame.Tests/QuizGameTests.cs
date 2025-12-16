using QuizGameApp;
using Xunit;

public class QuizGameTests
{
    [Fact]
    public void NewGame_ShouldStartWithZeroValues()
    {
        var game = new QuizGame();

        Assert.Equal(0, game.CorrectAnswers);
        Assert.Equal(0, game.TotalQuestions);
        Assert.Equal(0, game.Score);
        Assert.Equal(0, game.Accuracy);
    }

    [Fact]
    public void AddCorrectAnswer_ShouldIncreaseScoreAndCounters()
    {
        var game = new QuizGame();

        game.AddCorrectAnswer();

        Assert.Equal(1, game.CorrectAnswers);
        Assert.Equal(1, game.TotalQuestions);
        Assert.Equal(10, game.Score);
        Assert.Equal(100, game.Accuracy);
    }

    [Fact]
    public void AddIncorrectAnswer_ShouldIncreaseOnlyTotalQuestions()
    {
        var game = new QuizGame();

        game.AddIncorrectAnswer();

        Assert.Equal(0, game.CorrectAnswers);
        Assert.Equal(1, game.TotalQuestions);
        Assert.Equal(0, game.Score);
        Assert.Equal(0, game.Accuracy);
    }

    [Fact]
    public void Accuracy_ShouldCalculateCorrectly()
    {
        var game = new QuizGame();

        game.AddCorrectAnswer();
        game.AddIncorrectAnswer();
        game.AddCorrectAnswer();

        Assert.Equal(2, game.CorrectAnswers);
        Assert.Equal(3, game.TotalQuestions);
        Assert.Equal(20, game.Score);
        Assert.Equal(66.66666666666666, game.Accuracy, 5);
    }

    [Fact]
    public void Restart_ShouldResetAllValues()
    {
        var game = new QuizGame();

        game.AddCorrectAnswer();
        game.AddIncorrectAnswer();
        game.Restart();

        Assert.Equal(0, game.CorrectAnswers);
        Assert.Equal(0, game.TotalQuestions);
        Assert.Equal(0, game.Score);
        Assert.Equal(0, game.Accuracy);
    }
}
