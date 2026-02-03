using System.Diagnostics;
namespace SimpleStore.Middlewares;
public class LoggerMiddleware{
    private readonly RequestDelegate _next;
    private readonly ILogger<LoggerMiddleware> _logger;

    public LoggerMiddleware(RequestDelegate next,
    ILogger<LoggerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();
        await _next(context);
        stopwatch.Stop();
        TimeSpan timeSpan = stopwatch.Elapsed;
        _logger.LogInformation($"execution time:- {timeSpan}");

    }

}