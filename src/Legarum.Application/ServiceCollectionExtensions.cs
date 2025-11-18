using Legarum.Application.Commands;
using Legarum.Application.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace Legarum.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register command handlers
        services.AddScoped<IUploadDocumentHandler, UploadDocumentHandler>();
        services.AddScoped<ITriggerAnalysisHandler, TriggerAnalysisHandler>();
        
        // Register query handlers
        services.AddScoped<IGetDocumentHandler, GetDocumentHandler>();
        services.AddScoped<IListDocumentsHandler, ListDocumentsHandler>();
        
        return services;
    }
}