# BeerSolutions.Apaczka

.NET client for the [Apaczka](https://www.apaczka.pl) Web API v2 ([API documentation](https://api-docs.apaczka.pl)). Unofficial, not affiliated with Apaczka or Alsendo.

Requires .NET 10.

```shell
dotnet add package BeerSolutions.Apaczka
```

## Usage

Generate the App ID and App Secret in the Apaczka panel and add them to the configuration. Keep the secret out of source control, for example in user secrets or an environment variable (`Apaczka__AppSecret`).

```json
{
  "Apaczka": {
    "AppId": "your_app_id",
    "AppSecret": "your_app_secret"
  }
}
```

Bind `ApaczkaOptions` and register the client:

```csharp
builder.Services.Configure<ApaczkaOptions>(builder.Configuration.GetSection("Apaczka"));
builder.Services.AddApaczka();
```

The options are validated when the application starts.

Inject `IApaczkaClient`:

```csharp
using BeerSolutions.Apaczka;
using BeerSolutions.Apaczka.Requests;

public sealed class Shipping(IApaczkaClient apaczka)
{
    public async Task<byte[]> CreateLabelAsync(int serviceId, Address sender, Address receiver, CancellationToken cancellationToken)
    {
        var order = new Order
        {
            ServiceId = serviceId,
            Address = new OrderAddresses { Sender = sender, Receiver = receiver },
            Parcels = [new Parcel { Type = ParcelType.Package, Length = 30, Width = 20, Height = 10, Weight = 1.5m }],
            Pickup = new Pickup { Type = PickupType.Self },
            Content = "Books",
        };

        var created = await apaczka.SendOrderAsync(order, cancellationToken);
        var waybill = await apaczka.GetWaybillAsync(created.Id, cancellationToken);
        return waybill.Content.ToArray();
    }
}
```

Some carriers issue no label through the API; `Waybill.Type` is then `custom` and `Content` is empty.

Service IDs differ between accounts, so they are not an enum; `GetServiceStructureAsync` lists yours. Amounts are integers in grosze (1 PLN = 100), dimensions are in centimetres and weights in kilograms. The exception is `GetMeAsync`, which returns amounts exactly as sent, because the API does not state their unit.

## Errors

All exceptions derive from `ApaczkaException`:

| Exception | Meaning |
| --- | --- |
| `ApaczkaApiException` | The API rejected the request. `Status` and `ApiMessage` say why. |
| `ApaczkaTransportException` | Network error or timeout. |
| `ApaczkaResponseException` | The response is not valid JSON or has an unexpected shape. |
| `ApaczkaWebhookException` | `ApaczkaWebhookParser.Parse` rejected a webhook. |

`ApiMessage` can quote personal data from the request, so it is not part of `Message`.

Reads are retried twice after a network error. Writes are never retried: after a transport or response error from `SendOrderAsync` the order may exist, so check `GetOrdersAsync` before sending it again. For the same reason, do not add a retrying resilience handler to the HTTP client.

## Webhooks

Set `Order.PushTrackingUrl` to receive tracking updates. `ApaczkaWebhookParser` verifies the signature and has no dependency on ASP.NET Core; pass it the raw request body:

```csharp
app.MapPost("/apaczka/tracking", async (HttpRequest request, ApaczkaWebhookParser parser) =>
{
    using var reader = new StreamReader(request.Body);
    if (!parser.TryParse(await reader.ReadToEndAsync(), out var notification))
    {
        return Results.Unauthorized();
    }

    foreach (var status in notification.Statuses)
    {
        // status.Status is one of the WebhookStatus constants
    }

    return Results.Ok();
});
```

`TryParse` also returns `false` when the signature matches but the content cannot be read. Use `Parse` and log the message of `ApaczkaWebhookException` to tell the two apart.

The signature has no timestamp, so the same body can be delivered or replayed more than once. Handle notifications idempotently.

## Sandbox

```json
{
  "Apaczka": {
    "BaseAddress": "https://panel-sandbox.apaczka.pl/api/v2/"
  }
}
```

Apaczka grants sandbox access on request:

1. [Contact Apaczka](https://www.apaczka.pl/kontakt/) with the IP addresses you will use for the API and the test panel.
2. Register a sandbox account with the link they send back.
3. Generate the App ID and App Secret in the Web API tab of the sandbox panel. Production keys do not work there.

The sandbox offers only some of the carriers. Tracking and dispatch codes do not work there.

## Tests

`dotnet test` runs the unit tests. Integration tests are skipped unless their environment variables are set.

| Tests | Variables | Effect |
| --- | --- | --- |
| Sandbox | `APACZKA_SANDBOX_APP_ID`, `APACZKA_SANDBOX_APP_SECRET` | Create and cancel an order in the sandbox. |
| Production | `APACZKA_PRODUCTION_READS=1`, `APACZKA_APP_ID`, `APACZKA_APP_SECRET` | Only read. |

## License

[MIT](LICENSE). Test fixtures adapted from AlsendoOneSDK are covered by [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).
