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
