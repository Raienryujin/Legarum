using Legarum.Application.AI;
using Legarum.Application.Interfaces;
using Legarum.Infrastructure.Persistence;
using Legarum.Infrastructure.Repositories;
using Legarum.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Legarum.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Add DbContext
        services.AddDbContext<LegarumDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection") 
                ?? "Data Source=legarum.db"));

        // Add repositories
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        
        // Add storage and text extraction services
        services.AddScoped<IDocumentStorage, LocalFileStorage>();
        services.AddScoped<ITextExtractionService, StubTextExtractionService>();
        
        // Add AI client
        services.AddScoped<IAiClient, DummyAiClient>();
        
        return services;
    }
}