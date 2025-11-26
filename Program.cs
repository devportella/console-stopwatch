Run();

static void Run()
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("⏱️  Stopwatch");
        Console.WriteLine();
        Console.WriteLine("Enter a duration like 10s (10 seconds) or 10m (10 minutes):");
        Console.WriteLine();
        Console.WriteLine("Type 0 to exit.");
        Console.WriteLine();
        Console.Write("Your input: ");

        var input = Console.ReadLine()?.Trim().ToLowerInvariant();

        if (input == "0")
            return;

        if (string.IsNullOrEmpty(input))
        {
            Notify("Invalid input. Try again.");
            continue;
        }

        if (!TryParseDurationToSeconds(input, out var totalSeconds))
        {
            Notify("Invalid format. Use e.g. 10s or 10m.");
            continue;
        }

        PreStart();
        Start(totalSeconds);
        Notify("Time's up! Press any key to return to the menu...");
        Console.ReadKey(true);
    }
}

static bool TryParseDurationToSeconds(string input, out int seconds)
{
    seconds = 0;

    if (input.Length < 2)
    {
        return false;
    }

    var timeValue = input[..^1];
    char timeUnit = input[^1];

    if (!int.TryParse(timeValue, out var duration))
    {
        return false;
    }

    seconds = timeUnit switch
    {
        's' => duration,
        'm' => checked(duration * 60),
        _ => 0
    };

    return seconds > 0;
}

static void PreStart()
{
    Console.Clear();
    Console.WriteLine("Ready...");
    Thread.Sleep(900);
    Console.WriteLine("Set...");
    Thread.Sleep(900);
    Console.WriteLine("Go!");
    Thread.Sleep(1800);
}

static void Start(int totalSeconds)
{
    for (int elapsed = 1; elapsed <= totalSeconds; elapsed++)
    {
        Console.Clear();
        Console.WriteLine($"Elapsed: {elapsed}s");
        Thread.Sleep(1000);
    }
}

static void Notify(string message)
{
    Console.WriteLine();
    Console.WriteLine(message);
    Thread.Sleep(3600);
}