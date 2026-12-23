using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Xunit;
using XipHub.XipSign.Sdk.Client;
using XipHub.XipSign.Sdk.Model;

namespace XipHub.XipSign.Sdk.Tests;

// The calls a connected app makes: its access token goes out as an API key does and no print, error
// or redirect gives it away; a signing request is read, each value a document was filled with held
// to its kind's members, and a kind added later handed on as it came; it is signed with its texts,
// its ticks and the signer's words; a signing request's document link and a new webhook's secret are
// read but not printed; and a webhook is deleted by a 204 alone.
public class ConnectedAppSpecs
{
    private const string Id = ContractSpecs.Id;

    // A document's and a mark's SHA-256, made of one letter so that no scan takes it for a secret.
    private static readonly string Hash = new string('a', 64);

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    private static XipSignClient Connected(StandIn standIn) => standIn.Client(credential: StandIn.Token);

    // The document's example of an operation's answer, to change as a spec needs.
    private static JObject Example(string operationId) =>
        (JObject)Contract.Parsed(Contract.Load().Example(operationId));

    // The value of a signing request's first filled field, where the answer gives it as written.
    private static async Task<SigningRequestFilledInnerValue> ValueRead(string written)
    {
        var body = Example("getSigningRequest");
        body["filled"][0]["value"] = Contract.Parsed(written);

        var request = await Connected(new StandIn(200, body.ToString())).GetSigningRequestAsync(Id, Cancel);

        return request.Filled[0].Value;
    }

    // The client's one credential is an API key or a connected app's access token, and both go out as
    // a bearer token, so what keeps a key from logs, errors and other hosts holds for a token too.
    [Fact]
    public async Task AnAccessTokenIsSentAsAKeyIsAndNoPrintErrorOrRedirectGivesItAway()
    {
        var redirected = new StandIn(new Answer(302, Location: "https://example.com/elsewhere"));
        var client = Connected(redirected);

        var thrown = await Assert.ThrowsAsync<ApiException>(() => client.GetConnectionAsync(Cancel));
        var refused = await Assert.ThrowsAsync<ApiException>(
            () => Connected(new StandIn(401, ClientSpecs.Refusal)).GetConnectionAsync(Cancel));
        var unsendable = Assert.Throws<ArgumentException>(() => new XipSignClient(StandIn.Token + "\n"));

        Assert.Equal(302, thrown.ErrorCode);
        var sent = Assert.Single(redirected.Requests);
        Assert.Equal(new[] { "Bearer " + StandIn.Token }, sent.Values("Authorization"));
        Assert.Null(sent.Request.Headers.Authorization);
        foreach (var shown in new object[] { client, client.Configuration, client.ApiClient, thrown, refused, unsendable })
        {
            Assert.DoesNotContain(StandIn.Token, shown.ToString());
        }
    }

    [Fact]
    public async Task EachKindOfFilledValueIsReadWithItsMembers()
    {
        var text = await ValueRead("{\"kind\":\"text\",\"text\":\"$250,000\"}");
        var day = await ValueRead("{\"kind\":\"day\",\"day\":\"2026-12-10\"}");
        var box = await ValueRead("{\"kind\":\"checkbox\",\"checked\":true}");
        var file = await ValueRead("{\"kind\":\"file\",\"name\":\"Proof of funds.pdf\"}");
        var mark = await ValueRead(
            "{\"kind\":\"mark\",\"mark_sha256\":\"" + Hash + "\",\"signer\":{\"name\":\"Jordan Reyes\"}}");

        Assert.Equal("$250,000", text.Text);
        Assert.Equal(new DateTime(2026, 12, 10), day.Day);
        Assert.True(box.Checked);
        Assert.Equal("Proof of funds.pdf", file.Name);
        Assert.Equal(Hash, mark.MarkSha256);
        Assert.Equal("Jordan Reyes", mark.Signer.Name);
        foreach (var value in new[] { text, day, box, file, mark })
        {
            Assert.Empty(value.AdditionalProperties);
        }
    }

    // A kind added later may name a member as a known kind does and give it another type, so its
    // members are read into none of the known kinds'. Written again, a value is as it came.
    [Fact]
    public async Task AKindOfValueAddedLaterAndAMemberAKnownKindGainsAreHandedOnAsTheyCame()
    {
        const string later = "{\"kind\":\"amount\",\"text\":250000,\"currency\":\"USD\"}";
        const string gained = "{\"kind\":\"text\",\"text\":\"$250,000\",\"day\":\"soon\"}";

        var amount = await ValueRead(later);
        var text = await ValueRead(gained);

        Assert.Equal("amount", amount.Kind);
        Assert.Null(amount.Text);
        Assert.True(amount.AdditionalProperties.ContainsKey("currency"));
        Assert.Equal("$250,000", text.Text);
        Assert.Null(text.Day);
        Assert.True(text.AdditionalProperties.ContainsKey("day"));
        Assert.True(JToken.DeepEquals(Contract.Parsed(later), Contract.Parsed(amount.ToJson())), amount.ToJson());
        Assert.True(JToken.DeepEquals(Contract.Parsed(gained), Contract.Parsed(text.ToJson())), text.ToJson());
    }

    [Theory]
    [InlineData("null")]
    [InlineData("\"text\"")]
    [InlineData("{}")]
    [InlineData("{\"text\":\"$250,000\"}")]
    [InlineData("{\"kind\":null}")]
    [InlineData("{\"kind\":1}")]
    [InlineData("{\"kind\":\"text\"}")]
    [InlineData("{\"kind\":\"text\",\"text\":null}")]
    [InlineData("{\"kind\":\"text\",\"text\":1}")]
    [InlineData("{\"kind\":\"day\",\"day\":\"2026-02-30\"}")]
    [InlineData("{\"kind\":\"day\",\"day\":\"2026-12-10T00:00:00Z\"}")]
    [InlineData("{\"kind\":\"day\",\"day\":\"+12026-12-10\"}")]
    [InlineData("{\"kind\":\"day\",\"day\":[2026,12,10]}")]
    [InlineData("{\"kind\":\"checkbox\",\"checked\":\"true\"}")]
    [InlineData("{\"kind\":\"file\"}")]
    [InlineData("{\"kind\":\"mark\",\"mark_sha256\":\"example\"}")]
    [InlineData("{\"kind\":\"mark\",\"mark_sha256\":\"example\",\"signer\":{}}")]
    [InlineData("{\"kind\":\"mark\",\"mark_sha256\":\"example\",\"signer\":{\"name\":1}}")]
    public async Task AFilledValueShortOfItsKindsMembersMakesTheAnswerOneThatCantBeRead(string written)
    {
        var thrown = await Assert.ThrowsAsync<ApiException>(() => ValueRead(written));

        Assert.Equal(200, thrown.ErrorCode);
        Assert.Equal(Messages.AnswerUnreadable, thrown.Message);
        Assert.Null(thrown.ErrorContent);
        Assert.Null(thrown.InnerException);
    }

    [Fact]
    public async Task AnAttachmentFieldAndAKindAddedLaterAreRead()
    {
        var body = Example("getSigningRequest");
        var attachment = (JObject)body["fields"][0].DeepClone();
        attachment["kind"] = "attachment";
        attachment["label"] = "Proof of funds";
        attachment["max_bytes"] = 10485760;
        attachment["shown_when"] = Contract.Parsed("{\"field_id\":\"" + Id + "\",\"checked\":true}");
        attachment["attached"] = Contract.Parsed(
            "{\"sha256\":\"" + Hash + "\",\"name\":\"Proof.pdf\",\"pages\":2}");
        var stamp = (JObject)body["filled"][0].DeepClone();
        stamp["kind"] = "stamp";
        body["fields"] = new JArray(attachment);
        body["filled"] = new JArray(stamp);

        var read = await Connected(new StandIn(200, body.ToString())).GetSigningRequestAsync(Id, Cancel);

        var field = read.Fields[0];
        Assert.Equal("attachment", field.Kind);
        Assert.Equal("Proof of funds", field.Label);
        Assert.Equal(10485760L, field.MaxBytes);
        Assert.Equal(Id, field.ShownWhen.FieldId);
        Assert.True(field.ShownWhen.Checked);
        Assert.Equal("Proof.pdf", field.Attached.Name);
        Assert.Equal(2L, field.Attached.Pages);
        Assert.Equal("stamp", read.Filled[0].Kind);
    }

    [Fact]
    public async Task ASigningRequestIsSignedWithItsTextsItsTicksAndAReference()
    {
        var request = new SignSigningRequest(
            new List<SignSigningRequestFieldsInner>
            {
                new SignSigningRequestFieldsInner(Id, "12 Alder Court"),
                new SignSigningRequestFieldsInner(Id, varChecked: false),
            },
            "America/New_York",
            reference: "closing-12");
        var standIn = new StandIn(200, Contract.Load().Example("signSigningRequest"));

        var signed = await Connected(standIn).SignSigningRequestAsync(Id, "sign-1", request, Cancel);

        var sent = (JObject)Contract.Parsed(Assert.Single(standIn.Requests).Body);
        Assert.Equal("12 Alder Court", (string)sent["fields"][0]["text"]);
        Assert.False(((JObject)sent["fields"][0]).ContainsKey("checked"));
        Assert.True(JToken.DeepEquals(
            Contract.Parsed("{\"field\":\"" + Id + "\",\"checked\":false}"), sent["fields"][1]));
        Assert.Equal("closing-12", (string)sent["reference"]);
        Assert.False(sent.ContainsKey("instruction"));
        Assert.Empty(Contract.Load().ReadRequest(standIn.Requests[0], ApiVersion.Value).Refused);
        Assert.Equal("signed", signed.RecipientStatus);
        Assert.Equal("sent", signed.EnvelopeStatus);
    }

    [Fact]
    public async Task ASigningRequestCanBeSignedOnTheSignersWordsInPlaceOfAReference()
    {
        var request = new SignSigningRequest(
            timeZone: "America/New_York", instruction: "Sign the closing agreement.");
        var standIn = new StandIn(200, Contract.Load().Example("signSigningRequest"));

        await Connected(standIn).SignSigningRequestAsync(Id, "sign-2", request, Cancel);

        var sent = (JObject)Contract.Parsed(Assert.Single(standIn.Requests).Body);
        Assert.Equal("Sign the closing agreement.", (string)sent["instruction"]);
        Assert.False(sent.ContainsKey("reference"));
        Assert.False(sent.ContainsKey("fields"));
        Assert.Empty(Contract.Load().ReadRequest(standIn.Requests[0], ApiVersion.Value).Refused);
    }

    [Fact]
    public async Task ADocumentsLinkAndANewWebhooksSecretAreReadButNotPrinted()
    {
        var subscribed = ContractSpecs.Body<CreateWebhook>(Contract.Load().Operations
            .Find(operation => operation.Id == "createWebhook").RequestExample);

        var signing = await Connected(new StandIn(200, Contract.Load().Example("getSigningRequest")))
            .GetSigningRequestAsync(Id, Cancel);
        var webhook = await Connected(new StandIn(201, Contract.Load().Example("createWebhook")))
            .CreateWebhookAsync("webhook-1", subscribed, Cancel);

        var link = signing.Documents[0].Link;
        Assert.StartsWith("https://", link.Url);
        Assert.StartsWith("whsec_", webhook.Secret);
        Assert.DoesNotContain(link.Url, link.ToString());
        Assert.Contains("  Url: *\n", link.ToString());
        Assert.DoesNotContain(webhook.Secret, webhook.ToString());
        Assert.Contains("  Secret: *\n", webhook.ToString());
    }

    [Fact]
    public async Task AnEventTypeAddedLaterIsReadInAnAnswer()
    {
        var subscribed = ContractSpecs.Body<CreateWebhook>(Contract.Load().Operations
            .Find(operation => operation.Id == "createWebhook").RequestExample);
        var body = Example("createWebhook");
        body["events"] = new JArray("recipient.viewed");

        var webhook = await Connected(new StandIn(201, body.ToString()))
            .CreateWebhookAsync("webhook-1", subscribed, Cancel);

        Assert.Equal("recipient.viewed", Assert.Single(webhook.Events));
    }

    [Fact]
    public async Task AFieldKindAddedLaterIsReadInASigningRequest()
    {
        var body = Example("getSigningRequest");
        body["fields"][0]["kind"] = "dropdown";
        body["filled"][0]["kind"] = "dropdown";

        var request = await Connected(new StandIn(200, body.ToString())).GetSigningRequestAsync(Id, Cancel);

        Assert.Equal("dropdown", request.Fields[0].Kind);
        Assert.Equal("dropdown", request.Filled[0].Kind);
    }

    // The API answers 204, so a 200, as a gateway's own page answers, deleted nothing that the SDK
    // can tell of.
    [Fact]
    public async Task AWebhookIsDeletedByA204Alone()
    {
        var standIn = new StandIn(204);

        await Connected(standIn).DeleteWebhookAsync(Id, Cancel);

        var sent = Assert.Single(standIn.Requests);
        Assert.Equal("DELETE", sent.Method);
        Assert.Equal("https://api.xipsign.com/webhooks/" + Id, sent.Address.AbsoluteUri);
    }

    [Theory]
    [InlineData("")]
    [InlineData("{}")]
    [InlineData("<html>Sign in to this network</html>")]
    public async Task NoAnswerAt200IsTakenForADeletedWebhook(string body)
    {
        var thrown = await Assert.ThrowsAsync<ApiException>(
            () => Connected(new StandIn(200, body)).DeleteWebhookAsync(Id, Cancel));

        Assert.Equal(200, thrown.ErrorCode);
        Assert.Equal(Messages.AnswerUnreadable, thrown.Message);
        Assert.Null(thrown.ErrorContent);
        Assert.Null(thrown.InnerException);
    }
}
