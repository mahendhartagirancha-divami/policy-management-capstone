using Microsoft.AspNetCore.Mvc.Filters;

namespace CapstoneProject.Filters
{
    public class GlobalTimeActionFilter : IActionFilter
    {
        private readonly ILogger<GlobalTimeActionFilter> logger;

        public GlobalTimeActionFilter(ILogger<GlobalTimeActionFilter> _logger)
        {
            this.logger = _logger;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            // Store request time
            var requestTime = DateTime.UtcNow;
            context.HttpContext.Items["RequestTime"] = requestTime;

            var method = context.HttpContext.Request.Method;
            var path = context.HttpContext.Request.Path;
            this.logger.LogInformation("Request started: {Method} {Path} at {RequestTime}", method, path, requestTime);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // Get response time
            var responseTime = DateTime.UtcNow;
            
            // Add timing information to response headers
            if (context.HttpContext.Items["RequestTime"] is DateTime requestTime)
            {
                // Calculate response generation time
                var duration = (responseTime - requestTime).TotalMilliseconds;
                
                var method = context.HttpContext.Request.Method;
                var path = context.HttpContext.Request.Path;
                var statusCode = context.HttpContext.Response.StatusCode;
                
                this.logger.LogInformation("Request completed: {Method} {Path} - Status: {StatusCode} - Duration: {Duration}ms", 
                    method, path, statusCode, duration.ToString("F2"));
                
                context.HttpContext.Response.Headers.Append("X-Request-Time", requestTime.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                context.HttpContext.Response.Headers.Append("X-Response-Time", responseTime.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                context.HttpContext.Response.Headers.Append("X-Response-Generated-Time-Ms", duration.ToString("F2"));
            }
        }
    }
}
