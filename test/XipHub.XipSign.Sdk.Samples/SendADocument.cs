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
