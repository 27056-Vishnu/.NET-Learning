using ExternalApiCaller.Controllers;

namespace ExternalApiCaller
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddHealthChecks();
            builder.Services.AddControllers();

            builder.Services.AddHttpClient<JsonExternalApi>(client =>
            {
                client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com");
                client.Timeout = TimeSpan.FromSeconds(10);
            }); 

            builder.Services.AddSwaggerGen();

            //builder.Services.AddSingleton<JsonExternalApi>();



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.MapHealthChecks("/healthz");

            //app.MapGet("/health", () =>
            //            Results.Ok(new
            //            {
            //                status = "Healthy"
            //            }));

            app.Run();
        }
    }
}
