
using HelloWorld.CustomMiddleware;

namespace HelloWorld
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args); // Configure the kestral

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection(); // Build-in middleware used to redirect all the HTTP -> HTTPS request.
            app.UseMiddleware<LoggingMiddleWare>(); // Custom middleware, useed to log

            app.UseAuthorization();// Build-in

            app.MapControllers();// Map the respective Request to the controller

            app.Run();// Start the kestral
        }
    }
}
