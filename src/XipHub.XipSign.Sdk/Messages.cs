namespace XipHub.XipSign.Sdk
{
    // The SDK's own messages, each what happened and what to do. Their text never holds a key, a
    // secret, a signature or any of an answer.
    internal static class Messages
    {
        // The client's, where it is given no key a request can carry.
        internal const string ApiKeyMissing =
            "XipSign needs your API key or access token: new XipSignClient(apiKey). Make a key at "
            + Config.ApiKeysUrl + ".";

        // The client's, where its base URL is neither https nor http on this machine: the key would
        // go in the clear.
        internal const string NotHttps = "baseUrl needs an https address.";

        // A call's, where its answer can't be read as the API's.
        internal const string AnswerUnreadable = "The answer couldn't be read.";

        // A call's, where its id is missing, empty, "." or "..", which would make its path another
        // route's: {0} is the call's name, as GetEnvelope.
        internal const string IdMissing = "{0} needs an id.";

        // A call's, where a header's value holds anything but printable ASCII, a space included:
        // {0} is the header's name.
        internal const string HeaderUnsendable = "{0} needs printable ASCII, with no line break in it.";

        // WebhookVerificationException's, where a request isn't one XipSign signed with your secret.
        internal const string WebhookUnverified = "XipSign couldn't verify this webhook. Don't act on it.";
    }
}
