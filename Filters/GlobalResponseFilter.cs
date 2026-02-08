using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using CapstoneProject.Dtos;

namespace CapstoneProject.GlobalFilters;
public class GlobalResponseFilter : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        var result = context.Result;

        if (result is ObjectResult objectResult)
        {
            var statusCode = objectResult.StatusCode ?? 200;
            
            var response = new SuccessResponseDto<object>
            {
                Success = true,
                StatusCode = statusCode,
                Message = "Request processed successfully",
                Data = objectResult.Value,
                Timestamp = DateTime.UtcNow
            };
            
            context.Result = new ObjectResult(response)
            {
                StatusCode = statusCode
            };
        }
        
        await next();
    }
}