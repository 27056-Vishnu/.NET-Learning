using DependencyInjection.Service;

namespace DependencyInjection
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Check the enviromnent.
            Console.WriteLine(builder.Environment.EnvironmentName);

            // Add services to the container.

            builder.Services.AddControllers();

            // Try accessing the Respective enviromnent configuration file.
            Console.WriteLine($"{builder.Configuration.GetConnectionString("DefaultConnection")}");

            // It add the Scoped Dependency Injection.
            builder.Services.AddScoped<INotificationService, SmsService>();
            builder.Services.AddScoped<OrderService>();
            var app = builder.Build();


            // Middle-Ware pipeline
            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
