using System.Reflection;
using Asp.Versioning;
using Asp.Versioning.Builder;
using FileService.Core;
using FileService.Infrastructure.Postgres;
using FileService.Infrastructure.S3;
using Microsoft.EntityFrameworkCore;
using Serilog;
using SharedService.Framework.Endpoints;
using SharedService.Framework.Logging;
using SharedService.Framework.Middlewares;
using SharedService.Framework.Swagger;
using SharedService.Framework.Versioning;

namespace FileService.Web;

public static class Registration
{
    public static async Task<IApplicationBuilder> Configure(this WebApplication app)
    {
        app.UseCors(builder =>
        {
            builder.WithOrigins("http://localhost:3000", "http://localhost", "http://gateway")
                .AllowCredentials()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });

        app.UseExceptionMiddleware();
        app.UseRequestCorrelationId();
        app.UseSerilogRequestLogging();

        app.MapOpenApi();

        app.UseCustomSwaggerUI();

        if (app.Environment.IsDevelopment())
        {
            await using AsyncServiceScope scope = app.Services.CreateAsyncScope();

            await scope.UseAutoMigrateAsync();
        }

        ApiVersionSet versionSet = app.NewApiVersionSet()
            .HasApiVersion(new ApiVersion(1))
            .Build();

        RouteGroupBuilder apiGroup = app.MapGroup("api/v{version:apiVersion}").WithApiVersionSet(versionSet).DisableAntiforgery();

        app.MapEndpoints(apiGroup);

        return app;
    }

    public static IServiceCollection AddConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();

        services
            .AddCors()
            .AddVersioning()
            .AddOpenApi()
            .AddSerilogLogging(configuration, "FileService")
            .AddCustomOpenApi(configuration)
            .AddCore()
            .AddInfrastructurePostgres(configuration)
            .AddInfrastructureS3(configuration)
            .AddEndpoints(Assembly.Load("FileService.Core"));

        return services;
    }

    private static async Task UseAutoMigrateAsync(this AsyncServiceScope scope)
    {
        AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await dbContext.Database.MigrateAsync();
    }
}