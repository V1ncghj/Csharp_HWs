namespace Задача6;

internal class Program
{
    private static void Main()
    {
        var goblin = new Monster("Гоблин", 30);

        goblin.Died += name => Console.WriteLine($"[Лог] Монстр {name} убит");
        goblin.Died += name => Console.WriteLine($"[Опыт] +50 за {name}");

        goblin.TakeDamage(15);
        goblin.TakeDamage(20);
    }
}
