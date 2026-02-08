using Microsoft.AspNetCore.Mvc.Filters;

namespace CapstoneProject.Filters
{
    public class GlobalTimeActionFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            // Store request time
            var requestTime = DateTime.UtcNow;
            context.HttpContext.Items["RequestTime"] = requestTime;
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
                
                context.HttpContext.Response.Headers.Append("X-Request-Time", requestTime.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                context.HttpContext.Response.Headers.Append("X-Response-Time", responseTime.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                context.HttpContext.Response.Headers.Append("X-Response-Generated-Time-Ms", duration.ToString("F2"));
            }
        }
    }
}
