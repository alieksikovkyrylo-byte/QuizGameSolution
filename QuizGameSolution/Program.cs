using System;
using QuizGameApp;

class Program
{
    static void Main()
    {
        var game = new QuizGame();
        var random = new Random();

        const int steps = 10;

        Console.WriteLine("=== QUIZ GAME (Docker random mode) ===");
        Console.WriteLine($"Імітація відповідей користувача: {steps}\n");

        for (int i = 1; i <= steps; i++)
        {
            bool correct = random.Next(0, 2) == 1;

            if (correct)
            {
                game.AddCorrectAnswer();
                Console.WriteLine($"{i}. ПРАВИЛЬНА відповідь");
            }
            else
            {
                game.AddIncorrectAnswer();
                Console.WriteLine($"{i}. НЕПРАВИЛЬНА відповідь");
            }
        }

        Console.WriteLine("\n=== РЕЗУЛЬТАТ ===");
        Console.WriteLine($"Очки: {game.Score}");
        Console.WriteLine($"Питань: {game.TotalQuestions}");
        Console.WriteLine($"Правильних: {game.CorrectAnswers}");
        Console.WriteLine($"Точність: {game.Accuracy:F2}%");

        Console.WriteLine("\nПрограма завершила роботу коректно.");
    }
}
