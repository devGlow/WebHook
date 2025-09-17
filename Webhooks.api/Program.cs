using Microsoft.EntityFrameworkCore;
using Webhooks.api.Data;
using Webhooks.api.Models;
using Webhooks.api.Repositories;
using Webhooks.api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<InMemoryFactureRepository>();

builder.Services.AddSingleton<InMemoryWebhookSubscriptionRepository>();

builder.Services.AddHttpClient<WebhookDispatcher>();

builder.Services.AddDbContext<WebhooksDbContext>(options =>

    options.UseSqlServer(builder.Configuration.GetConnectionString("WebhooksDB")));

// Add services to the container.

var app = builder.Build();

// Configure the HTTP request pipeline.

// var summaries = new[]
// {
//     "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
// };

app.MapPost("webhooks/subscriptions", (
    CreateWebhookSubscriptionRequest request,
    //InMemoryWebhookSubscriptionRepository subscriptionRepository
    WebhooksDbContext dbContext
    ) =>
{
    var subscription = new WebhookSubscription(
        Guid.NewGuid(),
         request.EventType,
         request.WebhookUrl,
         DateTime.UtcNow);

    dbContext.WebhookSubscriptions.Add(subscription);

    return Results.Ok(subscription);

 });

app.MapPost("/factures", async (
    CreateFactureRequest request,
   // InMemoryFactureRepository factureRepository,
   WebhooksDbContext dbContext,
   WebhookDispatcher webhookDispatcher
    ) =>
{
    var facture = new Facture(Guid.NewGuid(), request.NomFournisseur, request.Montant, request.DateFacture, DateTime.UtcNow);

    dbContext.Factures.Add(facture);

    await webhookDispatcher.DispatchAsync("facture.created", facture);

    return Results.Ok(facture);

}).WithTags("Factures");


app.MapGet("/factures", async (WebhooksDbContext dbContext) =>
{
    return Results.Ok(await dbContext.Factures.ToListAsync());

}).WithTags("Factures");
// app.MapGet("/weatherforecast", () =>
// {
//     var forecast = Enumerable.Range(1, 5).Select(index =>
//         new WeatherForecast
//         (
//             DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
//             Random.Shared.Next(-20, 55),
//             summaries[Random.Shared.Next(summaries.Length)]
//         ))
//         .ToArray();
//     return forecast;
// });

app.Run();

// internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
// {
//     public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
// }
