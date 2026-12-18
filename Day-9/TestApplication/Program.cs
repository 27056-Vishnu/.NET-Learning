using ItemManagement.Repository;

namespace TestApplication
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddSingleton<IWorkItemRepository, WorkItemRepository>();
            builder.Services.AddSwaggerGen();
            var app = builder.Build();

            // Configure the HTTP request pipeline.

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}

// to access this class in test project, we need to make it public and partial.becuse internal by default in top level statements. so we can access this class in test project by making it public and partial.

//we explecitly defined the program class as public so now it's not needed.
//public partial class Program { }