using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class CompositeLogger : ILogger
{
    private readonly IEnumerable<ILogger> _loggers;

    public CompositeLogger(IEnumerable<ILogger> loggers)
    {
        _loggers = loggers;
    }

    public async Task<LogResult> LogAsync(string message)
    {
        var results = await Task.WhenAll(_loggers.Select(logger => logger.LogAsync(message)));
        bool allSuccess = results.All(r => r.Success);
        string errorMessages = string.Join("; ", results.Where(r => !string.IsNullOrEmpty(r.ErrorMessage)).Select(r => r.ErrorMessage));
        return new LogResult { Success = allSuccess, ErrorMessage = errorMessages };
    }
} 