# Webhook 
This solution is a simple implementation of Webhooks.

WebHook is a lightweight HTTP pattern providing a simple pub/submodel for wiring together Web APIs and SaaS services. https://learn.microsoft.com/en-us/aspnet/webhooks/

The solution contains **two projects**:

1. **WebhookReceiver** – A simple service to receive webhook payloads.  
2. **WebhookAPI** – A service to manage `Factures` and webhook subscriptions, and dispatch events to subscribed webhook endpoints.  

---

## Project 1: WebhookReceiver

**Description:**  
This is a minimal API that listens for incoming webhooks and prints the payload to the console.  

**Endpoints:**  

- `POST /webhook`  
  Receives webhook payloads and logs them to the console.  

**Code snippet:**
```csharp
app.MapPost("/webhook", async (HttpRequest request) =>
{
    using var reader = new StreamReader(request.Body);
    var body = await reader.ReadToEndAsync();
    Console.WriteLine("Received Webhook Payload: ");
    Console.WriteLine(body);
    return Results.Ok();
});
```
## Project 2: Webhook.api
**Description:**
This project allows creating Factures and webhook subscriptions, and dispatches events to subscribers in real-time.

**Technologies:**

- .NET Minimal API

- Entity Framework Core with SQL Server

- In-memory repositories for testing

- HttpClient for webhook dispatch

**Endpoints:**

Webhook Subscriptions
````
POST /webhooks/subscriptions
Creates a new webhook subscription.
````
**Request Body:**
````
{
  "eventType": "facture.created",
  "webhookUrl": "http://localhost:5000/webhook"
}
````

Factures
````
POST /factures
Creates a new facture and triggers webhook dispatch.
````
**Request Body:**
````
{
  "nomFournisseur": "Supplier Name",
  "montant": 1000,
  "dateFacture": "2025-09-17T00:00:00"
}

````
````
GET /factures
`````
Retrieves all stored factures.

