using Assistant.API.Hubs;
using Assistant.Application;
using Assistant.Application.Abstractions;
using Assistant.Application.DTOs;
using Assistant.Infrastructure;
using Assistant.Infrastructure.AI;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSignalR();

builder.Services.AddHttpClient<IChatModel, OllamaChatModel>(client =>
{
    client.BaseAddress = new Uri("http://localhost:11434");
});

builder.Services.AddPersistenceServices()
    .AddAiServices()
    .AddApplicationServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapHub<AssistantHub>("/hubs/assistant");

app.MapPost("/test", async (
    [FromBody]ChatRequest request,
    [FromServices]IAssistantOrchestrator orchestrator,
    CancellationToken cancellationToken) =>
{
    var result = await orchestrator.HandleAsync(request, cancellationToken);
    return Results.Ok(result);
});


app.Run();
