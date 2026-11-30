namespace Задача4;

internal class Program
{
    private static void Main()
    {
        var timer = new GameTimer(3);
        timer.TimeUp += () => Console.WriteLine("Время вышло!");

        timer.Tick();
        timer.Tick();
        timer.Tick();
    }
}
