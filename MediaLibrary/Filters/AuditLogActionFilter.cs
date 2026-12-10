using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MediaLibrary.Filters
{
    public class AuditLogActionFilter : IActionFilter
    {
        private readonly ILogger<AuditLogActionFilter> _logger;
        private Stopwatch? _stopwatch;

        public AuditLogActionFilter(ILogger<AuditLogActionFilter> logger)
        {
            _logger = logger;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();
            var user = context.HttpContext.User?.Identity?.Name ?? "Anonymous";
            _logger.LogInformation("Executing {Action} for user {User}", context.ActionDescriptor.DisplayName, user);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            _stopwatch?.Stop();
            var elapsedMs = _stopwatch?.ElapsedMilliseconds ?? 0;
            _logger.LogInformation("Executed {Action} in {ElapsedMs}ms", context.ActionDescriptor.DisplayName, elapsedMs);

            if (!context.HttpContext.Response.HasStarted)
            {
                context.HttpContext.Response.Headers["X-MediaLibrary-Execution-Ms"] = elapsedMs.ToString();
            }
        }
    }
}
