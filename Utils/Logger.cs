namespace CopilotRagCache.Utils;
public static class Logger
{
    private static readonly object _lock = new();
    public static void Info(string message)
    {
        lock (_lock)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[INFO] {DateTime.Now:T} {message}");
            Console.ResetColor();
        }
    }
}
