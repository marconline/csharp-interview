using System;
using System.Threading.Tasks;

public class ConsoleLogger : ILogger
{
    public async Task<LogResult> LogAsync(string message)
    {
        try
        {
            await Task.Run(() => Console.WriteLine($"{DateTime.Now:u} {message}"));
            return new LogResult { Success = true };
        }
        catch (Exception ex)
        {
            return new LogResult { Success = false, ErrorMessage = ex.Message };
        }
    }
} 