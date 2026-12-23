using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json.Linq;
using Xunit;
using XipHub.XipSign.Sdk.Model;

namespace XipHub.XipSign.Sdk.Tests;

// The check that a webhook came from XipSign is held to testdata/webhooks.json, the cases XipSign's
// other SDKs are held to, read as they are: each is taken, answering its event, or refused for its
// reason. The client's own VerifyWebhook checks against now, with the tolerance given or Standard
// Webhooks' five minutes, and reads the event as an answer is read, each value only of its member's
// kind and no list's item null. An event names the recipient whose turn it tells of, and none where
// it tells of no one's, and one with a role or a status added later is taken.
public class WebhookSpecs
{
    // The document's example of the event a completed envelope posts.
    private static string Body => Contract.Load().WebhookExamples["envelope.completed"];

    private static readonly Lazy<JArray> Held = new Lazy<JArray>(
        () => (JArray)Contract.Parsed(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "testdata", "webhooks.json")))["cases"]);

    public static TheoryData<string> Cases()
    {
        var names = new TheoryData<string>();
        foreach (var held in Held.Value)
        {
            names.Add((string)held["name"]);
        }
        return names;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void EachCaseIsTakenOrRefusedAsItSays(string name)
    {
        var held = Held.Value.Single(each => (string)each["name"] == name);
        var now = DateTimeOffset.FromUnixTimeSeconds((long)held["now"]);
        var tolerance = held["tolerance_seconds"] == null
            ? Config.WebhookTolerance
            : TimeSpan.FromSeconds((long)held["tolerance_seconds"]);
        var headers = ((JObject)held["headers"]).Properties()
            .Select(header => new KeyValuePair<string, string>(header.Name, (string)header.Value))
            .ToList();
        var secrets = held["secrets"].Select(secret => (string)secret).ToArray();
        var body = (string)held["body"];

        if (held["reason"] == null)
        {
            var read = Webhooks.VerifyAt(now, body, headers, tolerance, secrets);

            Assert.Equal((string)held["event"]["id"], read.Id);
            Assert.Equal((string)held["event"]["type"], read.Type);
        }
        else
        {
            var refused = Assert.Throws<WebhookVerificationException>(
                () => Webhooks.VerifyAt(now, body, headers, tolerance, secrets));

            Assert.Equal(Reason((string)held["reason"]), refused.Reason);
            Assert.Equal(Messages.WebhookUnverified, refused.Message);
        }
    }

    [Fact]
    public void EveryReasonIsOneACaseGives()
    {
        var given = Held.Value
            .Where(held => held["reason"] != null)
            .Select(held => Reason((string)held["reason"]))
            .Distinct()
            .OrderBy(reason => reason);

        Assert.Equal(Enum.GetValues<WebhookVerificationReason>().OrderBy(reason => reason), given);
    }

    [Fact]
    public void TheClientTakesAWebhookSignedNowAndNamesItsHeadersInAnyCase()
    {
        var secret = Secret();
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        var headers = new Dictionary<string, string>
        {
            ["Webhook-Id"] = "msg_1",
            ["WEBHOOK-TIMESTAMP"] = timestamp,
            ["Webhook-Signature"] = "v1," + Sign(secret, "msg_1", timestamp, Body),
        };

        var read = XipSignClient.VerifyWebhook(Body, headers, secret);

        Assert.Equal("envelope.completed", read.Type);
    }

    [Fact]
    public void TheClientRefusesAWebhookFurtherFromNowThanTheToleranceGiven()
    {
        var secret = Secret();
        var timestamp = DateTimeOffset.UtcNow.AddMinutes(-2).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        var headers = new Dictionary<string, string>
        {
            ["webhook-id"] = "msg_1",
            ["webhook-timestamp"] = timestamp,
            ["webhook-signature"] = "v1," + Sign(secret, "msg_1", timestamp, Body),
        };

        var refused = Assert.Throws<WebhookVerificationException>(
            () => XipSignClient.VerifyWebhook(Body, headers, TimeSpan.FromSeconds(60), secret));

        Assert.Equal(WebhookVerificationReason.TimestampOutsideTolerance, refused.Reason);
        Assert.Equal("envelope.completed", XipSignClient.VerifyWebhook(Body, headers, secret).Type);
    }

    // An event is read as the API's answers are: a value of another kind than its member's, which
    // Json.NET would read as the member's, a time in another form than RFC 3339's among them, leaves
    // a body that can't be read.
    [Theory]
    [InlineData("type", "5")]
    [InlineData("created_at", "\"12/14/2026\"")]
    [InlineData("data.recipients[0].order", "\"1\"")]
    [InlineData("data.documents[0].size_bytes", "true")]
    public void AnEventHoldingAValueOfAnotherKindIsRefused(string member, string json)
    {
        var secret = Secret();
        var parsed = (JObject)Contract.Parsed(Body);
        parsed.SelectToken(member).Replace(Contract.Parsed(json));
        var body = parsed.ToString();

        var refused = Assert.Throws<WebhookVerificationException>(
            () => XipSignClient.VerifyWebhook(body, SignedNow(secret, body), secret));

        Assert.Equal(WebhookVerificationReason.BodyInvalid, refused.Reason);
    }

    // An event is read as the API's answers are: a list holding a null item leaves a body that can't
    // be read.
    [Theory]
    [InlineData("data.recipients")]
    [InlineData("data.documents")]
    public void AnEventWhoseListHoldsANullItemIsRefused(string list)
    {
        var secret = Secret();
        var parsed = (JObject)Contract.Parsed(Body);
        ((JArray)parsed.SelectToken(list)).Add(JValue.CreateNull());
        var body = parsed.ToString();

        var refused = Assert.Throws<WebhookVerificationException>(
            () => XipSignClient.VerifyWebhook(body, SignedNow(secret, body), secret));

        Assert.Equal(WebhookVerificationReason.BodyInvalid, refused.Reason);
    }

    [Fact]
    public void AHeaderGivenTwiceIsReadWithEachOfItsValues()
    {
        var secret = Secret();
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        var headers = new List<KeyValuePair<string, string>>
        {
            new KeyValuePair<string, string>("webhook-id", "msg_1"),
            new KeyValuePair<string, string>("webhook-timestamp", timestamp),
            new KeyValuePair<string, string>("webhook-signature", "v1,c2lnbmVkIGJ5IGFub3RoZXI="),
            new KeyValuePair<string, string>("Webhook-Signature", "v1," + Sign(secret, "msg_1", timestamp, Body)),
        };

        Assert.Equal("envelope.completed", XipSignClient.VerifyWebhook(Body, headers, secret).Type);
    }

    [Fact]
    public void AnEventNamesTheRecipientWhoseTurnItTellsOfAndOtherwiseNone()
    {
        var naming = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var (name, example) in Contract.Load().WebhookExamples)
        {
            var recipient = (string)Contract.Parsed(example)["data"]["recipient_id"];

            Assert.Equal(recipient, Taken(example).RecipientId);
            if (recipient != null)
            {
                naming.Add(name);
            }
        }
        Assert.Equal(new[] { "recipient.approved", "recipient.handed_off", "recipient.signed" }, naming.ToArray());

        var given = RecipientSigned(data => { });
        var later = (JObject)Contract.Parsed(given);
        later["type"] = "recipient.viewed";

        Assert.Equal("recipient.viewed", Taken(later.ToString()).Type);
        Assert.Equal(Taken(given).RecipientId, Taken(later.ToString()).RecipientId);
    }

    // The recipient's id is the one member of an event the check refuses it for nowhere: an event
    // that is XipSign's is taken, and answers no recipient where it names none.
    [Theory]
    [InlineData(null)]
    [InlineData("1")]
    [InlineData("null")]
    public void AnEventIsTakenWhateverItsDataHoldsAsARecipient(string held)
    {
        var body = RecipientSigned(data =>
        {
            data.Remove("recipient_id");
            if (held != null)
            {
                data["recipient_id"] = Contract.Parsed(held);
            }
        });

        var read = Taken(body);

        Assert.Equal("recipient.signed", read.Type);
        Assert.Null(read.RecipientId);
    }

    [Fact]
    public void AnEventWithARoleAndAStatusAddedLaterIsTaken()
    {
        var parsed = (JObject)Contract.Parsed(Body);
        parsed["data"]["recipients"][0]["role"] = "witness";
        parsed["data"]["recipients"][0]["status"] = "delegated";

        var recipient = Taken(parsed.ToString()).Data.Recipients[0];

        Assert.Equal("witness", recipient.Role);
        Assert.Equal("delegated", recipient.Status);
    }

    [Fact]
    public void AnEventWithAnErrorCodeAddedLaterIsTaken()
    {
        var parsed = (JObject)Contract.Parsed(Body);
        parsed["data"]["seal_failure"] = new JObject
        {
            ["code"] = "seal_moved",
            ["failed_at"] = "2026-12-10T21:12:16.000Z",
        };

        Assert.Equal("seal_moved", Taken(parsed.ToString()).Data.SealFailure.Code);
    }

    // An event of XipSign's as the check takes it, signed now.
    private static WebhookEvent Taken(string body)
    {
        var secret = Secret();
        return XipSignClient.VerifyWebhook(body, SignedNow(secret, body), secret);
    }

    // The example of recipient.signed, its data changed.
    private static string RecipientSigned(Action<JObject> change)
    {
        var example = (JObject)Contract.Parsed(Contract.Load().WebhookExamples["recipient.signed"]);
        change((JObject)example["data"]);
        return example.ToString();
    }

    // The reason a case names, as webhooks.json writes it: secret_invalid is SecretInvalid.
    private static WebhookVerificationReason Reason(string written) =>
        Enum.Parse<WebhookVerificationReason>(string.Concat(
            written.Split('_').Select(word => char.ToUpperInvariant(word[0]) + word.Substring(1))));

    // A signing secret made for the spec, its key of one byte repeated so that no scan takes it for a
    // real one.
    internal static string Secret() => "whsec_" + Convert.ToBase64String(Enumerable.Repeat((byte)7, 32).ToArray());

    // The headers of a request carrying body that XipSign signed now with secret.
    internal static Dictionary<string, string> SignedNow(string secret, string body)
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        return new Dictionary<string, string>
        {
            ["webhook-id"] = "msg_1",
            ["webhook-timestamp"] = timestamp,
            ["webhook-signature"] = "v1," + Sign(secret, "msg_1", timestamp, body),
        };
    }

    private static string Sign(string secret, string id, string timestamp, string body)
    {
        using var mac = new HMACSHA256(Convert.FromBase64String(secret.Substring("whsec_".Length)));
        return Convert.ToBase64String(mac.ComputeHash(Encoding.UTF8.GetBytes(id + "." + timestamp + "." + body)));
    }
}
