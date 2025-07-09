using System;
using System.IO;
using System.Threading.Tasks;

public class FileLogger : ILogger
{
    private readonly string _filePath;

    public FileLogger(string filePath)
    {
        _filePath = filePath;
    }

    public async Task<LogResult> LogAsync(string message)
    {
        try
        {
            using (var writer = new StreamWriter(_filePath, append: true))
            {
                await writer.WriteLineAsync($"{DateTime.Now:u} {message}");
            }
            return new LogResult { Success = true };
        }
        catch (Exception ex)
        {
            return new LogResult { Success = false, ErrorMessage = ex.Message };
        }
    }
} 