using Project.Application.Interfaces.Services;
using Project.Application.Services.AI;
using Project.Application.Services.Events;
using Project.Application.Services.ProcessingJobs;
using Project.Application.Services.Videos;
using Project.Infrastructure.DependencyInjection;
namespace Project.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("ReactFrontend", policy =>
                {
                    policy
                        .WithOrigins("http://localhost:5173")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });
            builder.Services.AddInfrastructure(builder.Configuration);
            builder.Services.AddScoped<IVideoService, VideoService>();
            builder.Services.AddScoped<IProcessingJobService,ProcessingJobService>();
            builder.Services.AddScoped<IAnalysisResultsService,AnalysisResultsService>();
            builder.Services.AddScoped<IEventService, EventService>();
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddSwaggerGen();

            builder.WebHost.ConfigureKestrel(options =>
            {
                options.Limits.MaxRequestBodySize = 500_000_000;
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseCors("ReactFrontend");
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
