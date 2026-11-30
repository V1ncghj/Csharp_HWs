namespace Задача6;

public class Monster
{
    public string Name { get; }
    public int HP { get; private set; }

    public event Action<string> Died;

    public Monster(string name, int hp)
    {
        Name = name;
        HP = hp;
    }

    public void TakeDamage(int damage)
    {
        HP -= damage;
        if (HP < 0) HP = 0;

        if (HP == 0)
            Died?.Invoke(Name);
    }
}
