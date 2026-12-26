using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Xunit;
using XipHub.XipSign.Sdk.Api;
using XipHub.XipSign.Sdk.Client;
using XipHub.XipSign.Sdk.Model;

namespace XipHub.XipSign.Sdk.Tests;

// Each of the SDK's calls sends the request the API's document asks for: its method and path on the
// document's server, the key or access token as a bearer token, the version, and every parameter and
// body as the document's schemas take them. The calls are typed by the SDK, so they compile only as the
// generated code allows, and each request they send is read against the document itself. The
// stand-in answers each with the document's own example, which the SDK reads.
public class ContractSpecs
{
    internal const string Id = "01JF8Q4ZK3M7T2V9W5X1YH0RAB";

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    // The settings the SDK reads and writes a body with.
    private static readonly JsonSerializerSettings Settings = SdkSettings();

    private static JsonSerializerSettings SdkSettings()
    {
        using var client = new ApiClient("https://api.xipsign.com");
        return client.SerializerSettings;
    }

    // A body the SDK sends, read from the document's example of it.
    internal static T Body<T>(string example) => JsonConvert.DeserializeObject<T>(example, Settings);

    // One request of each operation, with arguments the document takes and, where it takes a body,
    // the document's example of it.
    internal static readonly Dictionary<string, Func<XipSignClient, string, Task>> Calls =
        new Dictionary<string, Func<XipSignClient, string, Task>>
        {
            ["convertDocument"] = (client, example) =>
                client.ConvertDocumentAsync(Body<ConvertDocument>(example), Cancel),
            ["createDraft"] = (client, example) =>
                client.CreateDraftAsync("draft-1", Body<CreateDraft>(example), Cancel),
            ["createEnvelope"] = (client, example) =>
                client.CreateEnvelopeAsync("envelope-1", Body<CreateEnvelope>(example), Cancel),
            ["createEnvelopeFromTemplate"] = (client, example) =>
                client.CreateEnvelopeFromTemplateAsync(Id, "template-1", Body<CreateEnvelopeFromTemplate>(example), Cancel),
            ["createSigningSession"] = (client, example) =>
                client.CreateSigningSessionAsync(Id, "session-1", Body<CreateSigningSession>(example), Cancel),
            ["getEnvelope"] = (client, example) => client.GetEnvelopeAsync(Id, Cancel),
            ["getSealedCopy"] = (client, example) => client.GetSealedCopyAsync(Id, Cancel),
            ["listEnvelopes"] = (client, example) =>
                client.ListEnvelopesAsync("completed", "cursor", limit: 20, cancellationToken: Cancel),
            ["searchEnvelopes"] = (client, example) =>
                client.SearchEnvelopesAsync(Body<SearchEnvelopes>(example), Cancel),
            ["voidEnvelope"] = (client, example) => client.VoidEnvelopeAsync(Id, "void-1", Cancel),
            ["getConnection"] = (client, example) => client.GetConnectionAsync(Cancel),
            ["listSigningRequests"] = (client, example) =>
                client.ListSigningRequestsAsync("cursor", limit: 20, cancellationToken: Cancel),
            ["getSigningRequest"] = (client, example) => client.GetSigningRequestAsync(Id, Cancel),
            ["signSigningRequest"] = (client, example) =>
                client.SignSigningRequestAsync(Id, "sign-1", Body<SignSigningRequest>(example), Cancel),
            ["createWebhook"] = (client, example) =>
                client.CreateWebhookAsync("webhook-1", Body<CreateWebhook>(example), Cancel),
            ["deleteWebhook"] = (client, example) => client.DeleteWebhookAsync(Id, Cancel),
        };

    [Fact]
    public void TheSdkHasACallForEveryOperationItOffersAndNoOther()
    {
        var offered = Sorted(Contract.Load().Offered().Select(operation => operation.Id));

        Assert.Equal(offered, Sorted(Calls.Keys));

        const string suffix = "WithHttpInfoAsync";
        var generated = typeof(XipSignApi)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Select(method => method.Name)
            .Where(name => name.EndsWith(suffix, StringComparison.Ordinal))
            .Select(name => char.ToLowerInvariant(name[0]) + name.Substring(1, name.Length - suffix.Length - 1));
        Assert.Equal(offered, Sorted(generated));
    }

    [Fact]
    public void TheSdkNamesTheVersionTheDocumentIsTheOneXipVersionTakes()
    {
        var document = Contract.Load();

        Assert.Equal(ApiVersion.Value, document.Version);
        Assert.All(
            document.Offered(),
            operation => Assert.Empty(document.VersionRefused(operation, ApiVersion.Value)));
    }

    [Fact]
    public async Task EachCallSendsItsRequestAsTheDocumentAsksAndReadsItsExample()
    {
        var document = Contract.Load();
        foreach (var operation in document.Offered())
        {
            var standIn = new StandIn(operation.Success, operation.Example);
            var credential = operation.TakesKey ? StandIn.Key : StandIn.Token;

            await Calls[operation.Id](standIn.Client(credential: credential), operation.RequestExample);

            var sent = Assert.Single(standIn.Requests);
            Assert.Equal(new[] { "Bearer " + credential }, sent.Values("Authorization"));
            var (id, refused) = document.ReadRequest(sent, ApiVersion.Value);
            Assert.Equal(operation.Id, id);
            Assert.Empty(refused);
            Assert.Empty(document.ReadAnswer(operation, operation.Success, operation.Example));
        }
    }

    [Theory]
    [InlineData("envelope.completed")]
    [InlineData("envelope.declined")]
    [InlineData("envelope.expired")]
    [InlineData("envelope.voided")]
    [InlineData("recipient.approved")]
    [InlineData("recipient.handed_off")]
    [InlineData("recipient.signed")]
    public void EachBodyTheWebhooksPostIsAnEventTheSdkReads(string name)
    {
        var document = Contract.Load();
        Assert.Equal(
            new[]
            {
                "envelope.completed",
                "envelope.declined",
                "envelope.expired",
                "envelope.voided",
                "recipient.approved",
                "recipient.handed_off",
                "recipient.signed",
            },
            document.Webhooks.Keys);
        var example = document.WebhookExamples[name];

        // A recipient's event names its recipient in its data, which the check reads.
        var secret = WebhookSpecs.Secret();
        var body = XipSignClient.VerifyWebhook(example, WebhookSpecs.SignedNow(secret, example), secret);
        var written = InItsData(Contract.Parsed(JsonConvert.SerializeObject(body, Settings)));

        Assert.Empty(document.Check(document.Webhooks[name], AsInstants(written, Contract.Parsed(example)), name));
        Assert.Equal(name, body.Type);
    }

    // The reader is held to failing too: each thing the document refuses in a request or an answer
    // is refused, by name, so that a spec reading the SDK's requests as fitting can fail.

    [Fact]
    public void TheReaderRefusesWhatARequestGetsWrong()
    {
        var document = Contract.Load();
        using var request = new HttpRequestMessage(
            HttpMethod.Get, "https://api.xipsign.com/envelopes?limit=101&sort=title");
        request.Headers.Add("Xip-Version", "2025-01-01");

        var (id, refused) = document.ReadRequest(new Sent(request, ""), ApiVersion.Value);

        Assert.Equal("listEnvelopes", id);
        Assert.Equal(
            new[]
            {
                "Authorization is not one bearer key",
                "Xip-Version is not " + ApiVersion.Value,
                "query limit is past its maximum of 100",
                "header Xip-Version is \"2025-01-01\", none of [\"" + document.Version + "\"]",
                "query sort is no parameter of listEnvelopes",
            },
            refused);
    }

    [Fact]
    public void TheReaderRefusesWhatAnAnswerGetsWrong()
    {
        var document = Contract.Load();
        var getEnvelope = document.Offered().Single(operation => operation.Id == "getEnvelope");

        var refused = document.ReadAnswer(getEnvelope, 200, "{\"id\":\"" + Id + "\",\"x\":1}");

        Assert.Contains("answer.title is missing", refused);
        Assert.Contains("answer.x is no member it takes", refused);
    }

    [Fact]
    public void TheReaderRefusesASchemaKeywordItDoesNotRead()
    {
        var refused = Contract.Load().Check(Contract.Parsed("{\"multipleOf\":2}"), Contract.Parsed("4"), "value");

        Assert.Equal(new[] { "value: the contract reads no multipleOf, which its schema gives" }, refused);
    }

    // An event answers the recipient whose turn it tells of itself, where the wire holds them in its
    // data, so what is written is put back where the wire has it.
    private static JToken InItsData(JToken written)
    {
        var members = (JObject)written;
        if (members.TryGetValue("recipient_id", out var recipient))
        {
            members.Remove("recipient_id");
            members["data"]["recipient_id"] = recipient;
        }
        return members;
    }

    private static List<string> Sorted(IEnumerable<string> names) =>
        names.OrderBy(name => name, StringComparer.Ordinal).ToList();

    // The SDK writes a time with its offset as +00:00, so each time written is held to the example's
    // at its place as an instant, and the example's own string takes its place.
    private static JToken AsInstants(JToken written, JToken example)
    {
        if (written is JObject members)
        {
            foreach (var member in members.Properties().ToList())
            {
                member.Value = AsInstants(member.Value, example?[member.Name]);
            }
        }
        else if (written is JArray items)
        {
            for (var index = 0; index < items.Count; index++)
            {
                items[index] = AsInstants(items[index], (example as JArray)?[index]);
            }
        }
        else if (written.Type == JTokenType.String && Regex.IsMatch((string)written, @"\A\d{4}-\d{2}-\d{2}T"))
        {
            Assert.Equal(
                DateTimeOffset.Parse((string)written, CultureInfo.InvariantCulture),
                DateTimeOffset.Parse((string)example, CultureInfo.InvariantCulture));
            return example.DeepClone();
        }
        return written;
    }
}
