namespace Задача7;

internal class Program
{
    private static List<int> Filter(List<int> numbers, Predicate<int> condition)
    {
        var result = new List<int>();

        foreach (int number in numbers)
        {
            if (condition(number))
                result.Add(number);
        }

        return result;
    }

    private static void Main()
    {
        var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        List<int> evens = Filter(numbers, n => n % 2 == 0);
        Console.WriteLine(string.Join(" ", evens));

        List<int> greaterThanFive = Filter(numbers, n => n > 5);
        Console.WriteLine(string.Join(" ", greaterThanFive));
    }
}
