var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var app = builder.Build();

// Configure the HTTP request pipeline.


app.MapPost("/webhook", async (HttpRequest request) =>
{
    using var reader = new StreamReader(request.Body);

    var body = await reader.ReadToEndAsync();

    Console.WriteLine("Received Webhook Payload: ");
    Console.WriteLine(body);
    return Results.Ok();
});



app.Run();

