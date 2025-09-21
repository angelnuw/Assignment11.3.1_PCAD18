
using Assignment11._3._1.Data;
using Microsoft.EntityFrameworkCore;

namespace Assignment11._3._1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // EF Core: register AppDbContext (SQLite example)
            builder.Services.AddDbContext<AppDbContext>(opt =>
                opt.UseSqlite("Data Source=app.db"));   // <-- change file/name if you like

            // Optional: allow desktop client to call the API
            builder.Services.AddCors(opt =>
            {
                opt.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
            });

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseCors("AllowAll");      // enable CORS
            app.UseAuthorization();

            app.MapControllers();
            app.Run();
        }
    }
}
