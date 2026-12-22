using Project.Application.Interfaces.Repositories;
using Project.Application.Interfaces.UnitOfWork;
using Project.Application.Interfaces.External.AI;
using Project.Infrastructure.Modules.Perception;
using Project.Infrastructure.Repositories;
using Project.Application.Interfaces.Services;
using Project.Application.Services.AI;
using Project.Infrastructure.Modules.VLM;
using Microsoft.Extensions.Hosting;
using Project.Infrastructure.Processing;
using Project.Infrastructure.Modules.LLM;
using Project.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Project.Application.Interfaces.Services;
using Project.Application.Services.AI;
using Microsoft.Extensions.Configuration;
using Project.Application.Interfaces.External;
using Project.Infrastructure.Storage;
using Microsoft.Extensions.DependencyInjection;
using Project.Infrastructure.Persistence;

namespace Project.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Database connection string 'DefaultConnection' was not found.");
        }
        // Repositories
        services.AddScoped<IVideoRepository, VideoRepository>();
        services.AddScoped<IProcessingJobRepository, ProcessingJobRepository>();
        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<IObservationRepository, ObservationRepository>();
        services.AddScoped<IVlmAnalysisRepository, VlmAnalysisRepository>();
        services.AddScoped<IVideoStorageService, VideoStorageService>();
        services.AddScoped<IPerceptionClient, MockPerceptionClient>();
        services.AddScoped<IAIResultHandlingService,AIResultHandlingService>();
        services.AddScoped<IVlmClient, MockVlmClient>();
        services.AddScoped<ILLMClient, MockLLMClient>();
        services.AddScoped<IAnalysisResultsService, AnalysisResultsService>();
        services.AddScoped<IRAGRetrievalService, RAGRetrievalService>();
        services.AddScoped<ILLMChatService, LLMChatService>();
        services.AddHostedService<ProcessingJobBackgroundService>();

        // Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWorkRep>();
        services.AddDbContext<ProjectDbContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }
}
