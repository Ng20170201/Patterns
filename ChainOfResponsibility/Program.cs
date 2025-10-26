public abstract class Logger
{
    protected Logger nextLogger;

    public void SetNext(Logger next)
    {
        nextLogger = next;
    }

    public void Log(string message, int level)
    {
        if (CanHandle(level))
        {
            Write(message);
        }
        else if (nextLogger != null)
        {
            nextLogger.Log(message, level);
        }
    }

    protected abstract bool CanHandle(int level);
    protected abstract void Write(string message);
}
public class InfoLogger : Logger
{
    protected override bool CanHandle(int level) => level == 1;
    protected override void Write(string message) =>
        Console.WriteLine($"INFO: {message}");
}

public class WarningLogger : Logger
{
    protected override bool CanHandle(int level) => level == 2;
    protected override void Write(string message) =>
        Console.WriteLine($"WARNING: {message}");
}

public class ErrorLogger : Logger
{
    protected override bool CanHandle(int level) => level == 3;
    protected override void Write(string message) =>
        Console.WriteLine($"ERROR: {message}");
}

class Program
{
    static void Main(string[] args)
    {
        var info = new InfoLogger();
        var warn = new WarningLogger();
        var error = new ErrorLogger();

        info.SetNext(warn);
        warn.SetNext(error);

        info.Log("All good", 1);
        info.Log("Something seems off", 2);
        info.Log("System failure", 3);
    }
}