using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("Starting application...");

        var fileLogger = new FileLogger("log.txt");
        var consoleLogger = new ConsoleLogger();
        var compositeLogger = new CompositeLogger(new List<ILogger> { fileLogger, consoleLogger });

        var result = await compositeLogger.LogAsync("Hello, this is a test log message!");

        Console.WriteLine($"Log Success: {result.Success}");
        if (!string.IsNullOrEmpty(result.ErrorMessage))
        {
            Console.WriteLine($"Errors: {result.ErrorMessage}");
        }

        Console.WriteLine("Application finished.");
    }
}
