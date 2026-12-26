using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Xunit;
using XipHub.XipSign.Sdk.Client;
using XipHub.XipSign.Sdk.Model;

namespace XipHub.XipSign.Sdk.Tests;

// What is sent and what is read: a member the document says may be null is read as null, one an
// answer can't be without is refused where it is missing or null, as is a list holding a null item,
// a value is read only from JSON of its member's kind, a time only in RFC 3339's form, an answer that
// has gained a member or a value is still read, a field's value is sent only where it is given, an
// address that is its own credential isn't printed, and an answer that can't be read is quoted by no
// error. A recipient's roles and a host's address are sent and read, with fields shown only once a
// box is checked, and a role, a status or an error code added later is read as it came.
public class AnswersSpecs
{
    private const string Id = ContractSpecs.Id;
    private const string At = "2026-12-10T21:12:16.000Z";
    private const string Address = "https://files.example.com/a?signature=example";

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    // The document's example of an operation's answer, to change as a spec needs.
    private static JObject Example(string operationId) =>
        (JObject)Contract.Parsed(Contract.Load().Example(operationId));

    // A stand-in that answers as the operation does, with body.
    private static StandIn Answering(string operationId, JObject body) =>
        new StandIn(Contract.Load().Operations.Single(operation => operation.Id == operationId).Success, body.ToString());

    private static Task<Envelope> Read(JObject envelope) =>
        Answering("getEnvelope", envelope).Client().GetEnvelopeAsync(Id, Cancel);

    [Fact]
    public async Task AnEnvelopeNotYetSealedOrSignedIsRead()
    {
        var body = Example("getEnvelope");
        body["status"] = "waiting";
        body["sealed_copy"] = null;
        body["seal_failure"] = null;
        var recipient = (JObject)body["recipients"][0];
        recipient["status"] = "waiting";
        recipient["signed_at"] = null;
        recipient["declined_at"] = null;
        recipient["decline_reason"] = null;

        var envelope = await Read(body);

        Assert.Null(envelope.SealedCopy);
        Assert.Null(envelope.SealFailure);
        Assert.Null(envelope.Recipients[0].SignedAt);
        Assert.Null(envelope.Recipients[0].DeclinedAt);
        Assert.Null(envelope.Recipients[0].DeclineReason);
    }

    [Fact]
    public async Task APageWithNoPageBeforeOrAfterItIsRead()
    {
        var body = Example("listEnvelopes");
        body["next_cursor"] = null;
        body["previous_cursor"] = null;
        body["data"][0]["declined_by"] = null;

        var page = await Answering("listEnvelopes", body).Client().ListEnvelopesAsync(cancellationToken: Cancel);

        Assert.Null(page.NextCursor);
        Assert.Null(page.PreviousCursor);
        Assert.Null(page.Data[0].DeclinedBy);
    }

    // Every member the document says an answer holds and may be null, in every answer's example, is
    // read as null: the set is the document's own, as scripts/answers.jq reads it for the models.
    [Fact]
    public async Task EachMemberTheDocumentSaysMayBeNullIsReadAsNull()
    {
        var document = Contract.Load();
        var nulled = 0;
        // A 204 has no body to change.
        foreach (var operation in document.Offered().Where(operation => operation.Success != 204))
        {
            var body = Contract.Parsed(operation.Example);
            nulled += document.NullEachNullable(document.AnswerSchema(operation, operation.Success), body);
            var standIn = new StandIn(operation.Success, body.ToString());

            await ContractSpecs.Calls[operation.Id](standIn.Client(), operation.RequestExample);
        }

        Assert.True(nulled > 0, "no example holds a member the document says may be null");
    }

    [Theory]
    [InlineData("sealed_copy")]
    [InlineData("title")]
    [InlineData("created_at")]
    [InlineData("recipients")]
    public async Task AnEnvelopeWithoutAMemberItCantBeWithoutIsAnError(string member)
    {
        var body = Example("getEnvelope");
        body.Remove(member);

        var thrown = await Assert.ThrowsAsync<ApiException>(() => Read(body));

        Assert.Equal(Messages.AnswerUnreadable, thrown.Message);
        Assert.Null(thrown.ErrorContent);
        Assert.Null(thrown.InnerException);
    }

    [Theory]
    [InlineData("title")]
    [InlineData("status")]
    [InlineData("created_at")]
    [InlineData("documents")]
    public async Task AnEnvelopeWithNullWhereTheDocumentTakesNoneIsAnError(string member)
    {
        var body = Example("getEnvelope");
        body[member] = null;

        var thrown = await Assert.ThrowsAsync<ApiException>(() => Read(body));

        Assert.Equal(Messages.AnswerUnreadable, thrown.Message);
    }

    // No list an answer holds takes a null item, as the document has it, nor JavaScript's undefined,
    // which Json.NET reads as one: the list by its path in an operation's example, and the item put
    // at its end.
    [Theory]
    [InlineData("getEnvelope", "recipients", "null")]
    [InlineData("getEnvelope", "documents", "null")]
    [InlineData("createEnvelope", "recipients", "null")]
    [InlineData("createEnvelope", "documents", "null")]
    [InlineData("listEnvelopes", "data", "null")]
    [InlineData("listEnvelopes", "data[0].recipients", "null")]
    [InlineData("listEnvelopes", "data[0].waiting_on", "null")]
    [InlineData("getEnvelope", "recipients", "undefined")]
    [InlineData("listEnvelopes", "data[0].waiting_on", "undefined")]
    public async Task AListHoldingANullItemIsAnError(string operationId, string list, string item)
    {
        var body = Example(operationId);
        ((JArray)body.SelectToken(list)).Add(Contract.Parsed(item));
        var request = Contract.Load().Operations.Single(operation => operation.Id == operationId).RequestExample;

        var thrown = await Assert.ThrowsAsync<ApiException>(
            () => ContractSpecs.Calls[operationId](Answering(operationId, body).Client(), request));

        Assert.Equal(Messages.AnswerUnreadable, thrown.Message);
        Assert.Null(thrown.ErrorContent);
        Assert.Null(thrown.InnerException);
    }

    // A value of another kind than its member's, which Json.NET would read as the member's: an
    // operation's example with one member changed, the member by its path and the JSON put there.
    public static TheoryData<string, string, string> OtherKinds() => new TheoryData<string, string, string>
    {
        { "getEnvelope", "title", "12" },
        { "getEnvelope", "title", "true" },
        { "getEnvelope", "created_at", "\"12/14/2026\"" },
        { "getEnvelope", "created_at", "\"14:30\"" },
        { "getEnvelope", "created_at", "\"2026-12-10 14:02:11Z\"" },
        { "getEnvelope", "created_at", "\"2026-12-10T14:02:11\"" },
        { "getEnvelope", "created_at", "\"2026-02-30T14:02:11Z\"" },
        { "getEnvelope", "created_at", "1765375331" },
        { "getEnvelope", "sealed_copy.size_bytes", "1.5" },
        { "getEnvelope", "sealed_copy.size_bytes", "\"268944\"" },
        { "getEnvelope", "sealed_copy.size_bytes", "true" },
        { "getEnvelope", "recipients[0].order", "1.0" },
        { "getEnvelope", "recipients[0].signed_at", "\"2026-12-10T21:12:04+05:60\"" },
        { "listEnvelopes", "has_more", "\"true\"" },
        { "listEnvelopes", "has_more", "1" },
    };

    [Theory]
    [MemberData(nameof(OtherKinds))]
    public async Task AValueOfAnotherKindThanItsMembersIsAnError(string operationId, string member, string json)
    {
        var body = Example(operationId);
        body.SelectToken(member).Replace(Contract.Parsed(json));
        var request = Contract.Load().Operations.Single(operation => operation.Id == operationId).RequestExample;

        var thrown = await Assert.ThrowsAsync<ApiException>(
            () => ContractSpecs.Calls[operationId](Answering(operationId, body).Client(), request));

        Assert.Equal(Messages.AnswerUnreadable, thrown.Message);
        Assert.Null(thrown.ErrorContent);
        Assert.Null(thrown.InnerException);
    }

    // A time is read in each of RFC 3339's forms, at the offset it came with: "T" and "Z" in either
    // case, and a fraction finer than a tenth of a microsecond cut there.
    [Theory]
    [InlineData("2026-12-10T14:02:11Z", 0)]
    [InlineData("2026-12-10T14:02:11.000Z", 0)]
    [InlineData("2026-12-10t14:02:11.0000000001z", 0)]
    [InlineData("2026-12-10T09:02:11-05:00", -300)]
    [InlineData("2026-12-11T01:32:11.000+11:30", 690)]
    public async Task ATimeIsReadInEachOfRfc3339sForms(string written, int offsetMinutes)
    {
        var body = Example("getEnvelope");
        body["created_at"] = written;

        var envelope = await Read(body);

        Assert.Equal(new DateTimeOffset(2026, 12, 10, 14, 2, 11, TimeSpan.Zero), envelope.CreatedAt);
        Assert.Equal(new TimeSpan(0, offsetMinutes, 0), envelope.CreatedAt.Offset);
    }

    [Fact]
    public async Task AMemberInsideAnAnswerIsHeldAsWell()
    {
        var missing = Example("getEnvelope");
        ((JObject)missing["recipients"][0]).Remove("signed_at");
        var empty = Example("getEnvelope");
        empty["recipients"][0]["email"] = null;

        foreach (var body in new[] { missing, empty })
        {
            var thrown = await Assert.ThrowsAsync<ApiException>(() => Read(body));

            Assert.Equal(Messages.AnswerUnreadable, thrown.Message);
        }
    }

    [Fact]
    public async Task AnAnswerThatGainsAMemberAndAValueIsRead()
    {
        var body = Example("getEnvelope");
        body["status"] = "archived";
        body["starred"] = true;

        var envelope = await Read(body);

        Assert.Equal("archived", envelope.Status);
        Assert.True(envelope.AdditionalProperties.ContainsKey("starred"));
    }

    [Fact]
    public async Task ARefusalsDetailsAreReadAsTheyCame()
    {
        var refusal = "{\"error\":{\"code\":\"invalid_request\",\"message\":\"example\",\"details\":"
            + "[{\"path\":\"expires_at\",\"at\":\"" + At + "\"}],\"request_id\":\"" + Id + "\"}}";

        var thrown = await Assert.ThrowsAsync<ApiException>(
            () => new StandIn(400, refusal).Client().GetEnvelopeAsync(Id, Cancel));

        var detail = ((JArray)thrown.Refusal().Details)[0];
        Assert.Equal("expires_at", (string)detail["path"]);
        // A string that looks like a time is still the string.
        Assert.Equal(JTokenType.String, detail["at"].Type);
        Assert.Equal(At, (string)detail["at"]);
    }

    // Four kinds of field take no value, and no kind takes null.
    [Fact]
    public async Task AFieldsValueIsSentOnlyWhereItIsGiven()
    {
        var standIn = Answering("createEnvelope", Example("createEnvelope"));
        var envelope = ContractSpecs.Body<CreateEnvelope>(Contract.Load().Operations
            .Single(operation => operation.Id == "createEnvelope").RequestExample);
        envelope.Fields = new List<CreateEnvelopeFieldsInner>
        {
            Field("signature", null),
            Field("text", "AC0001"),
            Field("checkbox", false),
        };

        await standIn.Client().CreateEnvelopeAsync("envelope-1", envelope, Cancel);

        var fields = Contract.Parsed(standIn.Requests[0].Body)["fields"];
        Assert.False(((JObject)fields[0]).ContainsKey("value"));
        Assert.Equal("AC0001", (string)fields[1]["value"]);
        Assert.Equal(JTokenType.Boolean, fields[2]["value"].Type);
        Assert.False((bool)fields[2]["value"]);
        Assert.Empty(Contract.Load().ReadRequest(standIn.Requests[0], ApiVersion.Value).Refused);
    }

    [Fact]
    public async Task AnAddressThatIsItsOwnCredentialIsNotPrinted()
    {
        var copy = Example("getSealedCopy");
        copy["url"] = Address;
        var session = Example("createSigningSession");
        session["embed_url"] = Address;
        var draft = Example("createDraft");
        draft["prepare_url"] = Address;

        var copied = await Answering("getSealedCopy", copy).Client().GetSealedCopyAsync(Id, Cancel);
        var opened = await Answering("createSigningSession", session).Client().CreateSigningSessionAsync(
            Id, "session-1", new CreateSigningSession(Id, "https://app.example-lender.com"), Cancel);
        var drafted = await Answering("createDraft", draft).Client().CreateDraftAsync(
            "draft-1", new CreateDraft("maya@example.com", new List<CreateDraftDocumentsInner>()), Cancel);

        Assert.Equal(Address, copied.Url);
        Assert.Equal(Address, opened.EmbedUrl);
        Assert.Equal(Address, drafted.PrepareUrl);
        foreach (var (read, member) in new (object, string)[] { (copied, "Url"), (opened, "EmbedUrl"), (drafted, "PrepareUrl") })
        {
            Assert.DoesNotContain("signature=example", read.ToString());
            Assert.Contains("  " + member + ": *\n", read.ToString());
        }
    }

    [Fact]
    public async Task AnAnswerWithMoreAfterItsJsonIsNotRead()
    {
        var body = Contract.Load().Example("getEnvelope") + "signature=example";

        var thrown = await Assert.ThrowsAsync<ApiException>(
            () => new StandIn(200, body).Client().GetEnvelopeAsync(Id, Cancel));

        Assert.Equal(Messages.AnswerUnreadable, thrown.Message);
        Assert.Null(thrown.ErrorContent);
        Assert.Null(thrown.InnerException);
    }

    [Theory]
    [InlineData("<html>signature=example</html>")]
    [InlineData("{\"id\":\"signature=example\"}")]
    [InlineData("")]
    [InlineData("null")]
    public async Task AnAnswerThatCannotBeReadIsQuotedByNoError(string body)
    {
        var thrown = await Assert.ThrowsAsync<ApiException>(
            () => new StandIn(200, body).Client().GetEnvelopeAsync(Id, Cancel));

        Assert.Equal(Messages.AnswerUnreadable, thrown.Message);
        Assert.Equal(200, thrown.ErrorCode);
        Assert.Null(thrown.ErrorContent);
        Assert.Null(thrown.InnerException);
    }

    [Fact]
    public async Task TheNewRolesAndFieldsAreSentAsTheDocumentTakesThem()
    {
        const string host = "maya@example.com";
        var example = Contract.Load().Operations
            .Single(operation => operation.Id == "createEnvelope").RequestExample;
        var envelope = ContractSpecs.Body<CreateEnvelope>(example);
        var first = envelope.Recipients.Count;
        envelope.Recipients.Add(
            new CreateEnvelopeRecipientsInner("Sam Okafor", "sam.okafor@example.com", role: "approver"));
        envelope.Recipients.Add(
            new CreateEnvelopeRecipientsInner("Lee Chen", "lee.chen@example.com", hostEmail: host));
        var attachment = Field("attachment", null);
        attachment.Label = "Proof of funds";
        attachment.ShownWhen = new CreateEnvelopeFieldsInnerShownWhen(2, true);
        envelope.Fields = new List<CreateEnvelopeFieldsInner>
        {
            Field("signature", null),
            Field("checkbox", null),
            attachment,
        };
        var templated = new CreateEnvelopeFromTemplate(
            envelope.Title,
            new List<CreateEnvelopeFromTemplateRecipientsInner>
            {
                new CreateEnvelopeFromTemplateRecipientsInner("Lee Chen", "lee.chen@example.com", host),
            },
            envelope.ExpiresAt);
        var standIn = Answering("createEnvelope", Example("createEnvelope"));

        await standIn.Client().CreateEnvelopeAsync("create-1", envelope, Cancel);
        await standIn.Client().CreateEnvelopeFromTemplateAsync(Id, "template-1", templated, Cancel);

        var created = Contract.Parsed(standIn.Requests[0].Body);
        Assert.Equal("approver", (string)created["recipients"][first]["role"]);
        Assert.Equal(host, (string)created["recipients"][first + 1]["host_email"]);
        var sent = created["fields"][2];
        Assert.Equal("attachment", (string)sent["kind"]);
        Assert.Equal("Proof of funds", (string)sent["label"]);
        Assert.True(JToken.DeepEquals(Contract.Parsed("{\"field\":2,\"checked\":true}"), sent["shown_when"]));
        Assert.Equal(host, (string)Contract.Parsed(standIn.Requests[1].Body)["recipients"][0]["host_email"]);
        Assert.Empty(Contract.Load().ReadRequest(standIn.Requests[0], ApiVersion.Value).Refused);
    }

    [Fact]
    public async Task AnApproverAHostAndAHandOffAreRead()
    {
        var body = Example("getEnvelope");
        var recipient = (JObject)body["recipients"][0];
        recipient["role"] = "approver";
        recipient["status"] = "handed_off";
        recipient["host_email"] = "maya@example.com";
        recipient["approved_at"] = At;
        recipient["handed_off_at"] = At;
        recipient["handed_off_to"] = Id;

        var read = (await Read(body)).Recipients[0];

        var at = new DateTimeOffset(2026, 12, 10, 21, 12, 16, TimeSpan.Zero);
        Assert.Equal("approver", read.Role);
        Assert.Equal("handed_off", read.Status);
        Assert.Equal("maya@example.com", read.HostEmail);
        Assert.Equal(at, read.ApprovedAt);
        Assert.Equal(at, read.HandedOffAt);
        Assert.Equal(Id, read.HandedOffTo);
    }

    [Fact]
    public async Task ARoleARecipientsStatusAndAnErrorCodeAddedLaterAreRead()
    {
        var body = Example("getEnvelope");
        body["recipients"][0]["role"] = "witness";
        body["recipients"][0]["status"] = "delegated";
        var refusal = "{\"error\":{\"code\":\"recipient_moved\",\"message\":\"stand-in\","
            + "\"request_id\":\"" + Id + "\"}}";

        var read = (await Read(body)).Recipients[0];
        var thrown = await Assert.ThrowsAsync<ApiException>(
            () => new StandIn(409, refusal).Client().GetEnvelopeAsync(Id, Cancel));

        Assert.Equal("witness", read.Role);
        Assert.Equal("delegated", read.Status);
        Assert.Equal("recipient_moved", thrown.Refusal().Code);
    }

    private static CreateEnvelopeFieldsInner Field(string kind, object value) =>
        new CreateEnvelopeFieldsInner(kind, 1, 1, 1, 72, 640, 216, 48, value: value);
}
