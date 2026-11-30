namespace Задача5;

public class Weapon
{
    public Func<int, int> DamageModifier;

    public int Attack(int baseDamage)
    {
        if (DamageModifier != null)
            return DamageModifier(baseDamage);

        return baseDamage;
    }
}
