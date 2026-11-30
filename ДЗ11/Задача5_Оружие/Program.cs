namespace Задача5;

internal class Program
{
    private static void Main()
    {
        var weapon = new Weapon();

        weapon.DamageModifier = dmg => dmg * 2;
        Console.WriteLine(weapon.Attack(10));

        weapon.DamageModifier = dmg => dmg + 5;
        Console.WriteLine(weapon.Attack(10));
    }
}
