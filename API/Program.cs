using Business.Mapping;
using Business.Services;
using Core.Interfaces;
using DataAccess.Contexts;
using DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. Veritabanı (AppDbContext) Kaydı
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // 2. DataAccess Katmanı Kaydı
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            // 3. Business Katmanı Kaydı
            builder.Services.AddScoped<ITaskService, TaskManager>();
            builder.Services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<TaskMappingProfile>();
            });
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // HTTP Request Pipeline (Middleware)
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.UseMiddleware<API.Middlewares.ExceptionMiddleware>();
            app.Run();
            
    }
    }
}





