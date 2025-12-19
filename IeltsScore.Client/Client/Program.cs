using IeltsScore.Domain.Models;
using IeltsScore.Application.Services;

class Program
{
    static void Main()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== IELTS SCORE CALCULATOR ===");
        Console.ResetColor();
        Console.WriteLine("To`plagan ballaririzni kiriting:");

        IeltsResult result = new IeltsResult
        {
            Listening = ReadScore("Listening"),
            Reading = ReadScore("Reading"),
            Writing = ReadScore("Writing"),
            Speaking = ReadScore("Speaking")
        };

        IeltsCalculator calculator = new IeltsCalculator();

        double finalBand = calculator.CalculateFinalBand(result);
        string level = calculator.GetLevel(finalBand);

        Console.WriteLine("\n============================");
        Console.WriteLine($"Ielst natijasi : {finalBand}");
        Console.WriteLine($"Daraja            : {level}");
        Console.WriteLine("============================");

        Console.WriteLine("\nPress ENTER to exit...");
        Console.ReadLine();
    }

    static double ReadScore(string name)
    {
        while (true)
        {
            Console.Write($"{name} score (0–9): ");
            if (double.TryParse(Console.ReadLine(), out double v) && v >= 0 && v <= 9)
                return v;

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Invalid! Enter number between 0 and 9.");
            Console.ResetColor();
        }
    }
}
