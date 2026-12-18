# xipsign-dotnet

XipSign's API for .NET, generated from its OpenAPI document, and a check that each webhook came
from XipSign.

## Send a document

Make a key in the [developer console](https://developer.xipsign.com/console/keys), then:

```csharp
using System;
using System.Collections.Generic;
using System.IO;
using XipHub.XipSign.Sdk;
using XipHub.XipSign.Sdk.Model;

class Program
{
    static void Main()
    {
        using (var xipsign = new XipSignClient(Environment.GetEnvironmentVariable("XIPSIGN_KEY")))
        {
            var envelope = xipsign.CreateEnvelope(
                Guid.NewGuid().ToString(),
                new CreateEnvelope(
                    title: "Closing agreement, 12 Alder Court",
                    documents: new List<CreateEnvelopeDocumentsInner>
                    {
                        new CreateEnvelopeDocumentsInner(
                            name: "Closing agreement.pdf",
                            contentType: "application/pdf",
                            contentBase64: Convert.ToBase64String(File.ReadAllBytes("Closing agreement.pdf"))),
                    },
                    recipients: new List<CreateEnvelopeRecipientsInner>
                    {
                        new CreateEnvelopeRecipientsInner(
                            name: "Jordan Reyes", email: "jordan.reyes@example.com", role: "signer"),
                    },
                    expiresAt: DateTimeOffset.UtcNow.AddDays(30)));
            Console.WriteLine(envelope.Id);
        }
    }
}
```

Each method of `XipSignClient` is an operation of the API, named by its operation id, with an
`Async` form, and answers the result or throws an `ApiException` for any other answer.

## Verify a webhook

```csharp
using System;
using System.Collections.Generic;
using XipHub.XipSign.Sdk;
using XipHub.XipSign.Sdk.Model;

class Receiver
{
    static WebhookEvent Received(string body, IDictionary<string, string> headers)
    {
        return XipSignClient.VerifyWebhook(
            body, headers, Environment.GetEnvironmentVariable("XIPSIGN_WEBHOOK_SECRET"));
    }
}
```

It answers the event, or throws a `WebhookVerificationException` whose `Reason` says why.
