using System;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Xunit;
using XipHub.XipSign.Sdk.Client;
using XipHub.XipSign.Sdk.Model;

namespace XipHub.XipSign.Sdk.Tests;

// What a host app sets for its whole process, which the specs in this collection set and put back:
// they run alone, after every other spec, so that no other spec runs under what they set.
[CollectionDefinition(nameof(HostGlobals), DisableParallelization = true)]
public class HostGlobals
{
}

// What a host app sets for its whole process reaches nothing the SDK sends or reads: over http no
// proxy is used, its own included, so that none is handed the key in the clear, and JSON is read and
// written by the SDK's settings alone, never the app's JsonConvert.DefaultSettings.
[Collection(nameof(HostGlobals))]
public class HostGlobalsSpecs
{
    private const string Id = ContractSpecs.Id;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    private static string EnvelopeBody => Contract.Load().Example("getEnvelope");

    // A host app's own JSON settings: a date format with no offset, which would write a time the API
    // refuses, and a member a model doesn't name refused, which would refuse an answer, a refusal or
    // an event that gains one.
    private static JsonSerializerSettings Hostile() => new JsonSerializerSettings
    {
        DateFormatString = "yyyy'-'MM'-'dd HH':'mm",
        MissingMemberHandling = MissingMemberHandling.Error,
    };

    [Fact]
    public async Task AHostAppsOwnJsonSettingsReachNothingTheSdkWritesOrReads()
    {
        // Each body is made before the app's settings are set, since the specs' own reading would
        // take them.
        var document = Contract.Load();
        var create = document.Operations.Single(operation => operation.Id == "createEnvelope");
        var envelope = ContractSpecs.Body<CreateEnvelope>(create.RequestExample);
        var sending = new StandIn(create.Success, create.Example);
        var answer = (JObject)Contract.Parsed(EnvelopeBody);
        answer["starred"] = true;
        var reading = new StandIn(200, answer.ToString());
        var refusal = (JObject)Contract.Parsed(ClientSpecs.Refusal);
        refusal["error"]["retry_after_seconds"] = 30;
        var refusing = new StandIn(401, refusal.ToString());
        var webhook = (JObject)Contract.Parsed(document.WebhookExamples["envelope.completed"]);
        webhook["attempt"] = 2;
        var body = webhook.ToString();
        var secret = WebhookSpecs.Secret();
        var headers = WebhookSpecs.SignedNow(secret, body);

        Envelope read;
        ApiErrorObject refused;
        WebhookEvent heard;
        var previous = JsonConvert.DefaultSettings;
        JsonConvert.DefaultSettings = Hostile;
        try
        {
            await sending.Client().CreateEnvelopeAsync("envelope-1", envelope, Cancel);
            read = await reading.Client().GetEnvelopeAsync(Id, Cancel);
            var thrown = await Assert.ThrowsAsync<ApiException>(() => refusing.Client().GetEnvelopeAsync(Id, Cancel));
            refused = thrown.Refusal();
            heard = XipSignClient.VerifyWebhook(body, headers, secret);
        }
        finally
        {
            JsonConvert.DefaultSettings = previous;
        }

        var expires = (string)Contract.Parsed(sending.Requests[0].Body)["expires_at"];
        Assert.Matches(@"\A\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d+)?(Z|[+-]\d{2}:\d{2})\z", expires);
        Assert.Equal(envelope.ExpiresAt, DateTimeOffset.Parse(expires, CultureInfo.InvariantCulture));
        Assert.True(read.AdditionalProperties.ContainsKey("starred"));
        Assert.Equal("unauthorized", refused.Code);
        Assert.Equal("envelope.completed", heard.Type);
    }

    [Fact]
    public async Task OverHttpNoProxyIsUsedNotEvenTheHostAppsOwn()
    {
        var proxy = new TcpListener(IPAddress.Loopback, 0);
        var api = new TcpListener(IPAddress.Loopback, 0);
        var previous = HttpClient.DefaultProxy;
        proxy.Start();
        api.Start();
        try
        {
            var proxied = new Uri("http://127.0.0.1:" + Port(proxy));
            HttpClient.DefaultProxy = new WebProxy(proxied);
            using var client = new XipSignClient(
                StandIn.Key,
                "http://127.0.0.1:" + Port(api),
                TimeSpan.FromSeconds(10),
                handler =>
                {
                    handler.UseProxy = true;
                    handler.Proxy = new WebProxy(proxied);
                });
            var answered = AnswerOnce(api, EnvelopeBody);

            var envelope = await client.GetEnvelopeAsync(Id, Cancel);

            var request = await answered;
            Assert.Equal(Id, envelope.Id);
            Assert.StartsWith("GET /envelopes/" + Id + " HTTP/1.1\r\n", request);
            Assert.False(proxy.Pending(), "a connection reached the proxy");
        }
        finally
        {
            HttpClient.DefaultProxy = previous;
            proxy.Stop();
            api.Stop();
        }
    }

    private static int Port(TcpListener listener) => ((IPEndPoint)listener.LocalEndpoint).Port;

    // Takes one connection on this machine, reads its request's head and answers it with 200 and
    // body: what it read.
    private static async Task<string> AnswerOnce(TcpListener listener, string body)
    {
        using var connection = await listener.AcceptTcpClientAsync(Cancel);
        using var stream = connection.GetStream();
        var head = new StringBuilder();
        var buffer = new byte[4096];
        while (!head.ToString().Contains("\r\n\r\n", StringComparison.Ordinal))
        {
            var read = await stream.ReadAsync(buffer, Cancel);
            if (read == 0)
            {
                break;
            }
            head.Append(Encoding.ASCII.GetString(buffer, 0, read));
        }
        var content = Encoding.UTF8.GetBytes(body);
        var answer = Encoding.ASCII.GetBytes(
            "HTTP/1.1 200 OK\r\nContent-Type: application/json\r\nContent-Length: " + content.Length
            + "\r\nConnection: close\r\n\r\n");
        await stream.WriteAsync(answer, Cancel);
        await stream.WriteAsync(content, Cancel);
        return head.ToString();
    }
}
