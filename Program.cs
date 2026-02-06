// Mini dice game: Roll higher than the target number to win. Supports multiple rounds.

Random random = new Random();

Console.WriteLine("Would you like to play? (Y/N)");
if (ShouldPlay())
{
    PlayGame();
}

void PlayGame()
{
    var play = true;

    while (play)
    {
        var target = RandomTarget();
        var roll = RandomRoll();

        Console.WriteLine($"Roll a number greater than {target} to win!");
        Console.WriteLine($"You rolled a {roll}");
        Console.WriteLine(WinOrLose(target, roll));
        Console.WriteLine("\nPlay again? (Y/N)");

        play = ShouldPlay();
    }
}

bool ShouldPlay()
{
    string input = Console.ReadLine();
    if (input != null)
    {
        return input.Trim().ToUpper() == "Y";
    }
    return false;
}

string WinOrLose(int target, int roll)
{
    if (roll > target)
    {
        return "You win!";
    }
    else
    {
        return "You lose!";
    }
}

int RandomTarget()
{
    return random.Next(1, 6);
}

int RandomRoll()
{
    return random.Next(1, 7);
}