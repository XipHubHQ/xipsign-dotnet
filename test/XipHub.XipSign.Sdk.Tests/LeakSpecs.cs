using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using XipHub.XipSign.Sdk.Client;
using XipHub.XipSign.Sdk.Model;

namespace XipHub.XipSign.Sdk.Tests;

// The API key reaches no log: nothing of a call is written out, no request or response left behind
// carries it, nothing the client holds is it, and no error shows it.
public class LeakSpecs
{
    private const string Key = StandIn.Key;
    private const string Id = ContractSpecs.Id;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    private static string EnvelopeBody => Contract.Load().Example("getEnvelope");

    [Fact]
    public async Task NothingOfACallIsWrittenOut()
    {
        var written = new StringWriter();
        using var listener = new TextWriterTraceListener(written);
        var (output, error) = (Console.Out, Console.Error);
        Console.SetOut(written);
        Console.SetError(written);
        Trace.Listeners.Add(listener);
        try
        {
            await new StandIn(200, EnvelopeBody).Client().GetEnvelopeAsync(Id, Cancel);
        }
        finally
        {
            Trace.Listeners.Remove(listener);
            Console.SetOut(output);
            Console.SetError(error);
        }

        // The runner may write its own lines meanwhile, so what is looked for is the key.
        Assert.DoesNotContain(Key, written.ToString());
    }

    [Theory]
    [InlineData(200)]
    [InlineData(401)]
    public async Task NoRequestOrResponseLeftBehindCarriesTheKey(int status)
    {
        // A refusal is the error that holds the most of its answer: its headers and its body.
        var standIn = new StandIn(status, status == 200 ? EnvelopeBody : ClientSpecs.Refusal);
        ApiResponse<Envelope> response = null;

        var thrown = await Record.ExceptionAsync(
            async () => response = await standIn.Client().GetEnvelopeWithHttpInfoAsync(Id, Cancel));

        Assert.Equal(new[] { "Bearer " + Key }, standIn.Requests[0].Values("Authorization"));
        Assert.Null(standIn.Requests[0].Request.Headers.Authorization);
        var refused = thrown as ApiException;
        var handedBack = response == null
            ? string.Join("\n", refused.Headers.SelectMany(header => header.Value)) + refused.ErrorContent
            : string.Join("\n", response.Headers.SelectMany(header => header.Value)) + response.RawContent;
        Assert.NotEmpty(handedBack);
        Assert.DoesNotContain(Key, handedBack);
    }

    [Fact]
    public async Task ARequestThatGetsNoAnswerKeepsNoKey()
    {
        foreach (var failure in new Exception[]
        {
            new HttpRequestException("connection refused"),
            new TaskCanceledException("took too long"),
            new InvalidOperationException("anything else"),
        })
        {
            var standIn = new StandIn(new Answer(0, Throws: failure));

            await Assert.ThrowsAnyAsync<Exception>(() => standIn.Client().GetEnvelopeAsync(Id, Cancel));

            Assert.Equal(new[] { "Bearer " + Key }, standIn.Requests[0].Values("Authorization"));
            Assert.Null(standIn.Requests[0].Request.Headers.Authorization);
        }
    }

    [Fact]
    public async Task NoErrorOfACallShowsTheKey()
    {
        foreach (var answer in new[]
        {
            new Answer(0, Throws: new HttpRequestException("connection refused")),
            new Answer(401, "{}"),
            new Answer(200, "{"),
            new Answer(302, Location: "https://example.com/"),
            new Answer(418),
        })
        {
            var thrown = await Assert.ThrowsAnyAsync<Exception>(
                () => new StandIn(answer).Client().GetEnvelopeAsync(Id, Cancel));

            Assert.DoesNotContain(Key, thrown.ToString());
            Assert.DoesNotContain(Key, (thrown as ApiException)?.ErrorContent as string ?? "");
        }
    }

    [Fact]
    public void PrintingTheClientShowsNoKey()
    {
        using var client = new XipSignClient(Key);

        foreach (var shown in new object[] { client, client.Configuration, client.ApiClient })
        {
            Assert.DoesNotContain(Key, shown.ToString());
        }
    }

    [Theory]
    [InlineData("first line\nsecond line")]
    [InlineData("clé")]
    [InlineData("two words")]
    [InlineData("key-with-a-newline-after\n")]
    [InlineData("a\tb")]
    public void AKeyNoHeaderCanCarryIsRefusedAndShownNowhere(string key)
    {
        var refused = Assert.Throws<ArgumentException>(() => new XipSignClient(key));

        Assert.Equal(Messages.ApiKeyMissing, refused.Message);
        Assert.DoesNotContain(key, refused.ToString());
    }

    [Fact]
    public async Task NothingTheClientHoldsIsTheKey()
    {
        Assert.True(Holds(new Hidden(Key), Key), "the walk doesn't reach private fields");
        using var client = new XipSignClient(Key, null, null, new Forgetful(EnvelopeBody));

        Assert.False(Holds(client, Key), "a new client holds the key");
        await client.GetEnvelopeAsync(Id, Cancel);
        Assert.False(Holds(client, Key), "after a call, the client holds the key");
    }

    private sealed class Hidden
    {
        private readonly object inside;

        public Hidden(string secret)
        {
            inside = new[] { new KeyValuePair<string, string>("name", secret) };
        }

        public override string ToString() => inside.GetType().Name;
    }

    // Answers like the API and keeps nothing of what it was sent.
    private sealed class Forgetful : HttpMessageHandler
    {
        private readonly string body;

        public Forgetful(string body)
        {
            this.body = body;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json"),
            });
        }
    }

    // Whether any string reached from value through every field, private ones too, and every
    // element holds the secret, as a tool that dumps an object reaches them.
    private static bool Holds(object value, string secret)
    {
        var seen = new HashSet<object>(ReferenceEqualityComparer.Instance);
        var left = new Stack<object>();
        left.Push(value);
        while (left.Count > 0)
        {
            var next = left.Pop();
            if (next is string text)
            {
                if (text.Contains(secret))
                {
                    return true;
                }
                continue;
            }
            // The runtime's own descriptions of types lead everywhere and hold no value of ours, and
            // a number's one field is the number again.
            if (next == null || next is MemberInfo || next is Assembly || next is Module
                || next is Enum || next.GetType().IsPrimitive || !seen.Add(next))
            {
                continue;
            }
            if (next is Array array)
            {
                foreach (var element in array)
                {
                    left.Push(element);
                }
                continue;
            }
            for (var type = next.GetType(); type != null; type = type.BaseType)
            {
                foreach (var field in type.GetFields(
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                {
                    if (!field.FieldType.IsPointer)
                    {
                        left.Push(field.GetValue(next));
                    }
                }
            }
        }
        return false;
    }
}
