using System.Diagnostics;

namespace HelloWorld.CustomMiddleware
{
    public class LoggingMiddleWare
    {
        private readonly RequestDelegate _next;
        public LoggingMiddleWare(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            await _next(context);

            stopwatch.Stop();

            Console.WriteLine(
                $"Method: {context.Request.Method} | " +
                $"Path: {context.Request.Path} | " +
                $"Status: {context.Response.StatusCode} | " +
                $"Duration: {stopwatch.ElapsedMilliseconds} ms");
        }
    }
}
