using Serilog;

namespace WebAPI.Extensions;

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseSwaggerUi(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
            return app;

        app.MapOpenApi();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/openapi/v1.json", "OpenAPI V1");
        });

        app.Lifetime.ApplicationStarted.Register(() =>
        {
            foreach (var url in app.Urls)
            {
                Log.Information("Swagger UI available at: {SwaggerUrl}", $"{url}/swagger");
                Log.Information(
                    "OpenAPI spec available at: {OpenApiUrl}",
                    $"{url}/openapi/v1.json"
                );
            }
        });

        return app;
    }
}
