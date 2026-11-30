namespace Задача4;

public class GameTimer
{
    private int seconds;

    public event Action TimeUp;

    public GameTimer(int seconds)
    {
        this.seconds = seconds;
    }

    public void Tick()
    {
        seconds--;

        if (seconds == 0)
            TimeUp?.Invoke();
    }
}
