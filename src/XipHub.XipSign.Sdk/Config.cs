using System;

namespace XipHub.XipSign.Sdk
{
    // The SDK's defaults: the one place each is set, which the code and its specs read, and which a
    // call may replace with a value of its own.
    internal static class Config
    {
        // How long a call waits for its answer, unless the client is given its own.
        internal static readonly TimeSpan Timeout = TimeSpan.FromSeconds(120);

        // How far a webhook's webhook-timestamp may be from now, either way, for VerifyWebhook to take
        // it, unless it is given its own: Standard Webhooks' five minutes.
        internal static readonly TimeSpan WebhookTolerance = TimeSpan.FromMinutes(5);

        // Where a key is made: the developer console's Keys, which the message for a missing key names.
        internal const string ApiKeysUrl = "https://developer.xipsign.com/console/keys";
    }
}
