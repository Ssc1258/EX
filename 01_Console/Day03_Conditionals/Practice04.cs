using System.Text;

namespace Day03_Conditionals;

public class UpDownGame
{
    public void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.Unicode;

        const int seed = 0;
        Random random = new(seed);
        int secretNumber = random.Next(1, 101);
    }
}