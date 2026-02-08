using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using CapstoneProject.Dtos;

namespace CapstoneProject.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<GlobalExceptionFilter> logger;

        public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> _logger)
        {
            this.logger = _logger;
        }

        public void OnException(ExceptionContext context)
        {
            var traceId = context.HttpContext.TraceIdentifier;
            var method = context.HttpContext.Request.Method;
            var path = context.HttpContext.Request.Path;
            
            this.logger.LogError(context.Exception, 
                "Exception occurred: {Method} {Path} - TraceId: {TraceId} - Exception: {ExceptionType}",
                method, path, traceId, context.Exception.GetType().Name);

            var errorCode = "INTERNAL_SERVER_ERROR";
            var message = "An unexpected error occurred. Please try again later.";
            var statusCode = 500;
            var errors = new List<string>();

            switch (context.Exception)
            {
                case UnauthorizedAccessException:
                    statusCode = 401;
                    errorCode = "UNAUTHORIZED";
                    message = context.Exception.Message ?? "Unauthorized access";
                    this.logger.LogWarning("Unauthorized access attempt: {Message}", message);
                    break;

                case KeyNotFoundException:
                    statusCode = 404;
                    errorCode = "RESOURCE_NOT_FOUND";
                    message = context.Exception.Message ?? "Resource not found";
                    this.logger.LogWarning("Resource not found: {Message}", message);
                    break;

                case InvalidOperationException:
                    statusCode = 400;
                    errorCode = "INVALID_OPERATION";
                    message = context.Exception.Message ?? "Invalid operation";
                    this.logger.LogWarning("Invalid operation: {Message}", message);
                    break;

                case ArgumentException:
                    statusCode = 400;
                    errorCode = "INVALID_ARGUMENT";
                    message = context.Exception.Message ?? "Invalid argument";
                    this.logger.LogWarning("Invalid argument: {Message}", message);
                    break;
            }

            var errorResponse = new ErrorResponseDto
            {
                ErrorCode = errorCode,
                statusCode = statusCode,
                Message = message,
                TraceId = traceId,
                Errors = errors.Count > 0 ? errors : null
            };

            context.Result = new ObjectResult(errorResponse)
            {
                StatusCode = statusCode
            };

            context.ExceptionHandled = true;
        }
    }
}
