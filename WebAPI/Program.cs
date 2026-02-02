using Auth;
using License;
using Order;
using Serilog;
using Shared.Infrastructure;
using Shared.Infrastructure.Data;
using WebAPI.Extensions;
using WebAPI.Middleware;
using WebAPI.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder
    .Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new MoneyJsonConverter()));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApiWithSecurityScheme();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddPipelineBehaviorMiddleware();

// Register modules
builder.Services.AddAuthModule();
builder.Services.AddLicenseModule();
builder.Services.AddOrderModule();

builder.Services.AddAuth(builder.Configuration);

builder.Host.UseSerilog(
    (context, configuration) =>
    {
        configuration.ReadFrom.Configuration(context.Configuration);
    }
);

var app = builder.Build();

app.UseSwaggerUi();

await ApplicationDbInitializer.InitializeAsync(app.Services);

app.UseSerilogRequestLogging();

app.UseHttpsRedirection();

// Serve static files and default document for the demo UI
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
