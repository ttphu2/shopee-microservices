using System.Reflection;
using System.Text.Json.Serialization;
using HealthChecks.UI.Client;
using Infrastructure.Exceptions;
using Infrastructure.Messaging.MassTransit;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Ordering.Application;
using Ordering.Infrastructure;
using Ordering.Infrastructure.Data;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, loggerConfig) =>
    loggerConfig.ReadFrom.Configuration(context.Configuration));

// Order status is sent and received as its name ("Pending"), not its number.
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddGlobalExceptionHandler();

builder.Services.AddEndpointsApiExplorer(); // discovers all API endpoints.
builder.Services.AddSwaggerGen();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddMessageBroker(builder.Configuration, typeof(Ordering.Application.DependencyInjection).Assembly);

var app = builder.Build();

var isGeneratingOpenApi = Assembly.GetEntryAssembly()?.GetName().Name == "dotnet-swagger";

// Apply pending migrations, creating the database on first run.
if (app.Environment.IsDevelopment() && !isGeneratingOpenApi)
{
    await DatabaseInitializer.InitializeAsync(app.Services);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    });
}

app.UseHttpsRedirection();

app.UseSerilogRequestLogging();

app.UseExceptionHandler();

app.MapControllers();

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.Run();
