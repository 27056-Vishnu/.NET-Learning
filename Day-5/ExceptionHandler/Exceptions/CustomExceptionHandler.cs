using Microsoft.AspNetCore.Diagnostics;

namespace ExceptionHandler.Exceptions
{
    public class CustomExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            httpContext.Response.ContentType = "application/json";

            var response = new
            {
                Success = false,
                Error = new
                {
                    Code = "INTERNAL_SERVER_ERROR",
                    Message = exception.Message,
                    TraceId = httpContext.TraceIdentifier
                }
            };  

            await httpContext.Response.WriteAsJsonAsync(
                response,
                cancellationToken);

            return true;
        }
    }
}
