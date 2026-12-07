using Serilog;

namespace Logger
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configure Serilog
            var logger = new LoggerConfiguration()
                .WriteTo.Console()
                .WriteTo.File("Logs/logs.txt",rollingInterval: RollingInterval.Day)
                .MinimumLevel.Information()
                .CreateLogger();
            builder.Logging.ClearProviders();
            builder.Logging.AddSerilog(); // Rest of steps remains same , Injecting using constructor and make use of the methods in services (ILogger<Service>)



            // It will Generate an environment friendly error output messsages for scenarios.
            builder.Services.AddProblemDetails();
            // Add services to the container.
            builder.Services.AddControllers();
            /*
            // Logger provider types

            builder.Logging.ClearProviders(); // Clear all the existing providers.

            builder.Logging.AddConsole();
            builder.Logging.AddEventLog();
            builder.Logging.AddDebug();
            */

            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}