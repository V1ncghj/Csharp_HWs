namespace Задача3;

internal class Program
{
    private static void Main()
    {
        var list = new MyList<int>();
        Console.WriteLine($"Size: {list.Size}, Capacity: {list.Capacity}");

        list.Add(10);
        list.Add(20);
        list.Add(30);
        list.Add(40);
        list.Add(50);
        Console.WriteLine($"Size: {list.Size}, Capacity: {list.Capacity}");

        Console.WriteLine(list[2]);

        list[0] = 99;
        Console.WriteLine(list[0]);

        list.Erase(1);
        Console.WriteLine($"Size: {list.Size}, Capacity: {list.Capacity}");
        Console.WriteLine(string.Join(" ", Enumerate(list)));

        list.Capacity = 10;
        Console.WriteLine($"Size: {list.Size}, Capacity: {list.Capacity}");
    }

    private static IEnumerable<int> Enumerate(MyList<int> list)
    {
        for (int i = 0; i < list.Size; i++)
            yield return list[i];
    }
}
