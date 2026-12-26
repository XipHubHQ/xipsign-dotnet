using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using XipHub.XipSign.Sdk.Client;
using ClientSettings = XipHub.XipSign.Sdk.Client.Configuration;

namespace XipHub.XipSign.Sdk.Tests;

// The client: it starts only with a key a header can carry, calls https addresses and this
// machine's alone, sends the key only there, names itself and the version it is made from, follows
// no redirect, uses no proxy over http, sends each call once, stops a call at its time, its answer's
// body read in it, refuses an id that would make its path another route's, reads a refusal in the
// API's words, the versions it names among them, and keeps the headers it came with.
public class ClientSpecs
{
    private const string Id = ContractSpecs.Id;

    internal const string Refusal =
        "{\"error\":{\"code\":\"unauthorized\",\"message\":\"example\",\"details\":[],\"request_id\":\""
        + Id + "\"}}";

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    private static string EnvelopeBody => Contract.Load().Example("getEnvelope");

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("two words")]
    [InlineData("first line\nsecond line")]
    [InlineData("a\tb")]
    [InlineData("clé")]
    public void RefusesToStartWithoutAKeyARequestCanCarry(string key)
    {
        var refused = Assert.Throws<ArgumentException>(() => new XipSignClient(key));

        Assert.Equal(Messages.ApiKeyMissing, refused.Message);
    }

    [Theory]
    [InlineData("http://api.xipsign.com")]
    [InlineData("ftp://api.xipsign.com")]
    [InlineData("http://localhost.example.com")]
    [InlineData("http://127.0.0.1.example.com")]
    [InlineData("https:api.xipsign.com")]
    [InlineData("api.xipsign.com")]
    [InlineData("not an address")]
    public void RefusesABaseUrlThatIsNotHttps(string url)
    {
        var refused = Assert.Throws<ArgumentException>(() => new XipSignClient(StandIn.Key, url));

        Assert.Equal(Messages.NotHttps, refused.Message);
    }

    [Theory]
    [InlineData(null, "https://api.xipsign.com/envelopes/" + Id)]
    [InlineData("https://api.example.com/", "https://api.example.com/envelopes/" + Id)]
    [InlineData("http://localhost:8080", "http://localhost:8080/envelopes/" + Id)]
    [InlineData("http://127.0.0.1:3000", "http://127.0.0.1:3000/envelopes/" + Id)]
    [InlineData("http://[::1]:3000", "http://[::1]:3000/envelopes/" + Id)]
    public async Task CallsTheApisOwnAddressUnlessGivenAnotherAndSendsTheKeyThere(string baseUrl, string called)
    {
        var standIn = new StandIn(200, EnvelopeBody);

        await standIn.Client(baseUrl).GetEnvelopeAsync(Id, Cancel);

        var sent = Assert.Single(standIn.Requests);
        Assert.Equal(called, sent.Address.AbsoluteUri);
        Assert.Equal(new[] { "Bearer " + StandIn.Key }, sent.Values("Authorization"));
    }

    [Fact]
    public async Task EachRequestCarriesTheKeyTheVersionAndTheSdksName()
    {
        var standIn = new StandIn(200, EnvelopeBody);

        await standIn.Client().GetEnvelopeAsync(Id, Cancel);

        var sent = Assert.Single(standIn.Requests);
        Assert.Equal(new[] { "Bearer " + StandIn.Key }, sent.Values("Authorization"));
        Assert.Equal(new[] { ApiVersion.Value }, sent.Values("Xip-Version"));
        Assert.Equal(new[] { "xipsign-dotnet/" + ClientSettings.Version }, sent.Values("User-Agent"));
    }

    [Theory]
    [InlineData("https://api.xipsign.com/envelopes", "Bearer " + StandIn.Key)]
    [InlineData("http://api.xipsign.com/envelopes", null)]
    [InlineData("https://api.xipsign.com.example.com/envelopes", null)]
    [InlineData("https://api.xipsign.com:8443/envelopes", null)]
    [InlineData("https://example.com/envelopes", null)]
    public async Task TheKeyGoesNowhereButTheApi(string address, string authorization)
    {
        var standIn = new StandIn(200);
        using var sending = new HttpMessageInvoker(new Signer("https://api.xipsign.com", StandIn.Key, standIn));
        using var request = new HttpRequestMessage(HttpMethod.Get, address);

        await sending.SendAsync(request, Cancel);

        var expected = authorization == null ? Array.Empty<string>() : new[] { authorization };
        Assert.Equal(expected, standIn.Requests[0].Values("Authorization"));
        Assert.Null(request.Headers.Authorization);
    }

    [Fact]
    public async Task ARequestsOwnAuthorizationGivesWayToTheKey()
    {
        var standIn = new StandIn(200);
        using var sending = new HttpMessageInvoker(new Signer("https://api.xipsign.com", StandIn.Key, standIn));
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.xipsign.com/envelopes");
        request.Headers.TryAddWithoutValidation("Authorization", "Bearer another");

        await sending.SendAsync(request, Cancel);

        Assert.Equal(new[] { "Bearer " + StandIn.Key }, standIn.Requests[0].Values("Authorization"));
    }

    [Fact]
    public void FollowsNoRedirectWhateverTheHandlerIsToldToDo()
    {
        HttpClientHandler configured = null;

        using var client = new XipSignClient(StandIn.Key, configure: handler =>
        {
            handler.AllowAutoRedirect = true;
            configured = handler;
        });

        Assert.False(configured.AllowAutoRedirect);
    }

    // A proxy over http would be handed the key in the clear; over https it carries only the tunnel.
    [Theory]
    [InlineData("http://localhost:8080", false)]
    [InlineData("http://127.0.0.1:3000", false)]
    [InlineData("http://[::1]:3000", false)]
    [InlineData("https://api.example.com", true)]
    [InlineData(null, true)]
    public void OverHttpNoProxyIsUsedWhateverTheHandlerIsToldAndOverHttpsItsProxyIsKept(string baseUrl, bool proxied)
    {
        HttpClientHandler configured = null;

        using var client = new XipSignClient(StandIn.Key, baseUrl, configure: handler =>
        {
            handler.UseProxy = true;
            handler.Proxy = new WebProxy("http://127.0.0.1:9");
            configured = handler;
        });

        Assert.Equal(proxied, configured.UseProxy);
    }

    [Theory]
    [InlineData(301)]
    [InlineData(302)]
    [InlineData(307)]
    public async Task ARedirectIsAnError(int status)
    {
        var standIn = new StandIn(new Answer(status, EnvelopeBody, Location: "https://example.com/elsewhere"));

        var thrown = await Assert.ThrowsAsync<ApiException>(() => standIn.Client().GetEnvelopeAsync(Id, Cancel));

        Assert.Equal(status, thrown.ErrorCode);
        Assert.Equal(Messages.AnswerUnreadable, thrown.Message);
        Assert.Single(standIn.Requests);
    }

    // Each call is sent once, and a failure to send it is thrown as it came. The SDK holds no retry
    // policy: the generator's RetryConfiguration, which a caller could set one on, and Polly, which
    // ran it, are left out, since an HttpClient doesn't send a request twice and under the policy a
    // failure to send came out as another error.
    [Fact]
    public async Task ACallIsSentOnceAndAFailureToSendItIsThrownAsItCame()
    {
        var failure = new HttpRequestException("connection refused");
        var standIn = new StandIn(new Answer(0, Throws: failure));

        var thrown = await Assert.ThrowsAsync<HttpRequestException>(() => standIn.Client().GetEnvelopeAsync(Id, Cancel));

        Assert.Same(failure, thrown);
        Assert.Single(standIn.Requests);
        var sdk = typeof(XipSignClient).Assembly;
        Assert.Null(sdk.GetType("XipHub.XipSign.Sdk.Client.RetryConfiguration"));
        Assert.DoesNotContain(
            sdk.GetReferencedAssemblies(),
            reference => reference.Name.StartsWith("Polly", StringComparison.Ordinal));
    }

    [Fact]
    public void ACallWaitsTheDefaultTimeUnlessToldAnother()
    {
        using var usual = new XipSignClient(StandIn.Key);
        using var shorter = new XipSignClient(StandIn.Key, timeout: TimeSpan.FromSeconds(5));

        Assert.Equal(TimeSpan.FromSeconds(120), Config.Timeout);
        Assert.Equal(Config.Timeout, usual.CallTimeout);
        Assert.Equal(TimeSpan.FromSeconds(5), shorter.CallTimeout);
        // The generated client times nothing of its own, so no timer of its races the HttpClient's.
        Assert.Equal(Timeout.InfiniteTimeSpan, usual.Configuration.Timeout);
    }

    [Fact]
    public async Task ACallWhoseAnswerNeverComesStopsAtItsTimeAndSaysItWasOne()
    {
        var standIn = new StandIn(new Answer(0, Never: true));

        var thrown = await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => standIn.Client(timeout: TimeSpan.FromMilliseconds(50)).GetEnvelopeAsync(Id, Cancel));

        Assert.IsType<TimeoutException>(thrown.InnerException);
    }

    // A call's time holds the whole call, its answer's body read in it: an answer that keeps coming
    // is cut off at the call's time, as one that never comes is, and no read starts the time again.
    [Fact]
    public async Task AnAnswerThatKeepsComingStopsAtTheCallsTimeAndSaysItWasOne()
    {
        var standIn = new StandIn(new Answer(200, Trickles: true));

        var thrown = await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => standIn.Client(timeout: TimeSpan.FromMilliseconds(300)).GetEnvelopeAsync(Id, Cancel));

        Assert.IsType<TimeoutException>(thrown.InnerException);
    }

    // Each call that puts an id in its path, by its name, each way it is made.
    public static TheoryData<string, string> IdCalls()
    {
        var calls = new TheoryData<string, string>();
        foreach (var name in IdCall.Keys)
        {
            foreach (var id in new[] { null, "", ".", ".." })
            {
                calls.Add(name, id);
            }
        }
        return calls;
    }

    private static readonly Dictionary<string, Func<XipSignClient, string, Task>> IdCall =
        new Dictionary<string, Func<XipSignClient, string, Task>>
        {
            ["GetEnvelope"] = (client, id) => client.GetEnvelopeAsync(id, Cancel),
            ["GetSealedCopy"] = (client, id) => Task.Run(() => client.GetSealedCopy(id)),
            ["VoidEnvelope"] = (client, id) => client.VoidEnvelopeAsync(id, "void-1", Cancel),
            ["CreateSigningSession"] = (client, id) => Task.Run(() => client.CreateSigningSession(id, "session-1", null)),
            ["CreateEnvelopeFromTemplate"] = (client, id) =>
                client.CreateEnvelopeFromTemplateAsync(id, "template-1", null, Cancel),
            ["GetSigningRequest"] = (client, id) => client.GetSigningRequestAsync(id, Cancel),
            ["SignSigningRequest"] = (client, id) => client.SignSigningRequestAsync(id, "sign-1", null, Cancel),
            ["DeleteWebhook"] = (client, id) => client.DeleteWebhookAsync(id, Cancel),
        };

    // An empty id asks the route above the call's, as GET /envelopes/ asks for the list, and
    // System.Uri takes "." and ".." out of a path, so each is refused before anything is sent.
    [Theory]
    [MemberData(nameof(IdCalls))]
    public async Task AnIdThatWouldAskAnotherRouteIsRefusedAndNothingIsSent(string name, string id)
    {
        var standIn = new StandIn(200, EnvelopeBody);

        var refused = await Assert.ThrowsAsync<ArgumentException>(() => IdCall[name](standIn.Client(), id));

        Assert.Equal(string.Format(CultureInfo.InvariantCulture, Messages.IdMissing, name), refused.Message);
        Assert.Empty(standIn.Requests);
    }

    // The seven calls that take an Idempotency-Key, by their names, each as it is called and as it is
    // awaited.
    private static readonly Dictionary<string, Func<XipSignClient, string, Task>> KeyCall =
        new Dictionary<string, Func<XipSignClient, string, Task>>
        {
            ["CreateDraft"] = (client, key) => Task.Run(() => client.CreateDraft(key, null)),
            ["CreateDraftAsync"] = (client, key) => client.CreateDraftAsync(key, null, Cancel),
            ["CreateEnvelope"] = (client, key) => Task.Run(() => client.CreateEnvelope(key, null)),
            ["CreateEnvelopeAsync"] = (client, key) => client.CreateEnvelopeAsync(key, null, Cancel),
            ["CreateEnvelopeFromTemplate"] = (client, key) =>
                Task.Run(() => client.CreateEnvelopeFromTemplate(Id, key, null)),
            ["CreateEnvelopeFromTemplateAsync"] = (client, key) =>
                client.CreateEnvelopeFromTemplateAsync(Id, key, null, Cancel),
            ["CreateSigningSession"] = (client, key) => Task.Run(() => client.CreateSigningSession(Id, key, null)),
            ["CreateSigningSessionAsync"] = (client, key) => client.CreateSigningSessionAsync(Id, key, null, Cancel),
            ["CreateWebhook"] = (client, key) => Task.Run(() => client.CreateWebhook(key, null)),
            ["CreateWebhookAsync"] = (client, key) => client.CreateWebhookAsync(key, null, Cancel),
            ["SignSigningRequest"] = (client, key) => Task.Run(() => client.SignSigningRequest(Id, key, null)),
            ["SignSigningRequestAsync"] = (client, key) => client.SignSigningRequestAsync(Id, key, null, Cancel),
            ["VoidEnvelope"] = (client, key) => Task.Run(() => client.VoidEnvelope(Id, key)),
            ["VoidEnvelopeAsync"] = (client, key) => client.VoidEnvelopeAsync(Id, key, Cancel),
        };

    // Each of those calls with each kind of key it refuses: a line break inside it, one at its end,
    // a character past ASCII, a tab, and the one character past the tilde.
    public static TheoryData<string, string> UnsendableKeys()
    {
        var calls = new TheoryData<string, string>();
        foreach (var name in KeyCall.Keys)
        {
            foreach (var key in new[]
            {
                "order-17\r\nX-Added: 1", "order-17\n", "commande-d\u00e9j\u00e0", "order\t17", "order-17\u007f",
            })
            {
                calls.Add(name, key);
            }
        }
        return calls;
    }

    // The words are the whole message, so it holds nothing of the key.
    [Theory]
    [MemberData(nameof(UnsendableKeys))]
    public async Task AKeyThatIsNotPrintableAsciiIsRefusedAndNothingIsSent(string name, string key)
    {
        var standIn = new StandIn(200, EnvelopeBody);

        var refused = await Assert.ThrowsAsync<ArgumentException>(() => KeyCall[name](standIn.Client(), key));

        Assert.Equal(
            string.Format(CultureInfo.InvariantCulture, Messages.HeaderUnsendable, "Idempotency-Key"),
            refused.Message);
        Assert.Empty(standIn.Requests);
    }

    // The space and the tilde are the first and the last character a key may hold, and a key in
    // quotes is sent with its quotes.
    [Theory]
    [InlineData("\"order 17\"")]
    [InlineData("order-17 ~")]
    public async Task AKeyOfPrintableAsciiIsSentAsItIs(string key)
    {
        var standIn = new StandIn(401, Refusal);

        await Assert.ThrowsAsync<ApiException>(() => standIn.Client().VoidEnvelopeAsync(Id, key, Cancel));

        Assert.Equal(key, Assert.Single(Assert.Single(standIn.Requests).Values("Idempotency-Key")));
    }

    [Fact]
    public async Task ARefusalIsReadInTheApisWords()
    {
        var standIn = new StandIn(401, Refusal);

        var thrown = await Assert.ThrowsAsync<ApiException>(() => standIn.Client().GetEnvelopeAsync(Id, Cancel));

        Assert.Equal(401, thrown.ErrorCode);
        Assert.Equal("unauthorized", thrown.Refusal().Code);
        Assert.Equal(Refusal, thrown.ErrorContent);
        Assert.DoesNotContain("example", thrown.Message);
    }

    // A refusal keeps the headers it came with, Retry-After among them, each found by its name in
    // any case.
    [Fact]
    public async Task ARefusalKeepsItsHeadersRetryAfterAmongThem()
    {
        var limited = Refusal.Replace("\"unauthorized\"", "\"rate_limit_exceeded\"");
        var standIn = new StandIn(new Answer(429, limited, RetryAfter: "30"));

        var thrown = await Assert.ThrowsAsync<ApiException>(() => standIn.Client().GetEnvelopeAsync(Id, Cancel));

        Assert.Equal(429, thrown.ErrorCode);
        Assert.Equal("rate_limit_exceeded", thrown.Refusal().Code);
        Assert.Equal("30", Assert.Single(thrown.Headers["Retry-After"]));
        Assert.Equal("30", Assert.Single(thrown.Headers["retry-after"]));
    }

    // A refusal of the version asked for names the versions the API takes, and a refusal prints as it
    // came, a member it left out left out.
    [Fact]
    public async Task ARefusalNamesTheVersionsTheApiTakesWhereItGivesThem()
    {
        var versions = Refusal.Replace("\"unauthorized\"", "\"version_invalid\"")
            .Replace("\"request_id\"", "\"valid_versions\":[\"" + ApiVersion.Value + "\"],\"request_id\"");

        var named = await Assert.ThrowsAsync<ApiException>(
            () => new StandIn(400, versions).Client().GetEnvelopeAsync(Id, Cancel));
        var unnamed = await Assert.ThrowsAsync<ApiException>(
            () => new StandIn(401, Refusal).Client().GetEnvelopeAsync(Id, Cancel));

        Assert.Equal(new[] { ApiVersion.Value }, named.Refusal().ValidVersions);
        Assert.Contains(ApiVersion.Value, named.Refusal().ToJson());
        Assert.Null(unnamed.Refusal().ValidVersions);
        Assert.DoesNotContain("valid_versions", unnamed.Refusal().ToJson());
    }

    [Fact]
    public async Task AnAnswerThatIsNoRefusalLeavesNothingButItsStatus()
    {
        var bodies = new[]
        {
            "",
            "null",
            "[]",
            "{}",
            "<html>signature=example</html>",
            "{\"message\":\"signature=example\"}",
            "{\"error\":{\"code\":\"signature=example\"}}",
            Refusal.Replace("\"message\":\"example\",", ""),
            Refusal + " signature=example",
            // A refusal's shape with values of other kinds, which Json.NET would read as strings.
            "{\"error\":{\"code\":1,\"message\":true,\"request_id\":5}}",
            Refusal.Replace("\"" + Id + "\"", "5"),
            // A refusal's shape with null where the document takes none: a member it may leave out,
            // and an item of that member's list.
            Refusal.Replace("\"request_id\"", "\"valid_versions\":null,\"request_id\""),
            Refusal.Replace("\"request_id\"", "\"valid_versions\":[null],\"request_id\""),
        };
        foreach (var status in new[] { 301, 307, 400, 401, 404, 429, 500, 502, 503 })
        {
            foreach (var body in bodies)
            {
                var standIn = new StandIn(
                    new Answer(status, body, Location: "https://storage.example.com/a?signature=example"));

                var thrown = await Assert.ThrowsAsync<ApiException>(
                    () => standIn.Client().GetEnvelopeAsync(Id, Cancel));

                Assert.Equal(Messages.AnswerUnreadable, thrown.Message);
                Assert.Equal(status, thrown.ErrorCode);
                Assert.Null(thrown.ErrorContent);
                Assert.Null(thrown.Headers);
                Assert.Null(thrown.InnerException);
                Assert.Null(thrown.Refusal());
            }
        }
    }

    [Fact]
    public void TheGeneratedErrorFactoryKeepsNoOtherAnswerEither()
    {
        var answer = new ApiResponse<object>(
            HttpStatusCode.BadGateway, new Multimap<string, string>(), null, "<html>signature=example</html>");

        var thrown = Assert.IsType<ApiException>(ClientSettings.DefaultExceptionFactory("GetEnvelope", answer));

        Assert.Equal(Messages.AnswerUnreadable, thrown.Message);
        Assert.Equal(502, thrown.ErrorCode);
        Assert.Null(thrown.ErrorContent);
        Assert.Null(thrown.Headers);
    }
}
