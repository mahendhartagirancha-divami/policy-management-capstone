using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using CapstoneProject.Dtos;

namespace CapstoneProject.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<GlobalExceptionFilter> _logger;

        public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
        {
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            _logger.LogError(context.Exception, "An unhandled exception occurred");

            var traceId = context.HttpContext.TraceIdentifier;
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
                    break;

                case KeyNotFoundException:
                    statusCode = 404;
                    errorCode = "RESOURCE_NOT_FOUND";
                    message = context.Exception.Message ?? "Resource not found";
                    break;

                case InvalidOperationException:
                    statusCode = 400;
                    errorCode = "INVALID_OPERATION";
                    message = context.Exception.Message ?? "Invalid operation";
                    break;

                case ArgumentException:
                    statusCode = 400;
                    errorCode = "INVALID_ARGUMENT";
                    message = context.Exception.Message ?? "Invalid argument";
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
