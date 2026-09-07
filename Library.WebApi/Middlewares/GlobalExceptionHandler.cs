using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
namespace Library.WebApi.Middlewares
{
    public class GlobalExceptionHandler: IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {  
        _logger.LogError(exception, "An unhandled exception occurred.");
            
            var problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError, 
                Title = "An unexpected error occurred.",
                Detail = " Please try again later or contact support if the problem persists."
            };
             httpContext.Response.StatusCode=StatusCodes.Status500InternalServerError;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
            return true;
             
        }
    }
}
