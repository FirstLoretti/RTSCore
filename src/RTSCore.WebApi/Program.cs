using System.Text.Json;
using System.Text.Json.Serialization;

using RTSCore.Application;
using RTSCore.Domain.Configurations;
using RTSCore.Infrastructure;
using RTSCore.WebApi;

using Scalar.AspNetCore;

using Serilog;
using Serilog.Sinks.SystemConsole.Themes;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console(
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}",
        theme: AnsiConsoleTheme.Code)
    .CreateLogger();
builder.Host.UseSerilog();

var configsPath = Path.Combine(builder.Environment.ContentRootPath, "gameconfigurations.json");
var gameConfigsJson = File.ReadAllText(configsPath);
var gameConfigs = JsonSerializer.Deserialize<GameConfigurations>(gameConfigsJson, new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true,
    Converters = { new JsonStringEnumConverter() }
}) ?? throw new InvalidOperationException("Failed to deserialize gameconfigurations.json");

builder.Services
    .AddApplicationLayer(gameConfigs)
    .AddInfrastructureLayer(builder.Configuration)
    .AddWebApiLayer(builder.Configuration, builder.Environment);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseExceptionHandler();
app.UseSerilogRequestLogging();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();