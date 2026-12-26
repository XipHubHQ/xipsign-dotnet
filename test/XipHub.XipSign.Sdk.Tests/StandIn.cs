using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace XipHub.XipSign.Sdk.Tests;

/// <summary>A request the stand-in was given, its headers and body as they went out.</summary>
internal sealed class Sent
{
    private readonly Dictionary<string, string[]> headers;

    public Sent(HttpRequestMessage request, string body)
    {
        Request = request;
        Method = request.Method.Method;
        Address = request.RequestUri;
        Body = body;
        headers = request.Headers
            .Concat(request.Content?.Headers ?? Enumerable.Empty<KeyValuePair<string, IEnumerable<string>>>())
            .ToDictionary(header => header.Key, header => header.Value.ToArray(), StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>The request itself, as it is once the call is over.</summary>
    public HttpRequestMessage Request { get; }

    public string Method { get; }

    public Uri Address { get; }

    public string Body { get; }

    /// <summary>The values a header went out with: none where it didn't.</summary>
    public string[] Values(string name) =>
        headers.TryGetValue(name, out var values) ? values : Array.Empty<string>();
}

/// <summary>
/// What the stand-in answers a request with: its body as given, or, where it trickles, one that keeps
/// coming.
/// </summary>
internal sealed record Answer(
    int Status,
    string Body = "",
    Exception Throws = null,
    string Location = null,
    bool Never = false,
    string RetryAfter = null,
    bool Trickles = false);

/// <summary>
/// Answers the SDK's requests in place of the API: a handler that keeps each request it is given,
/// and answers with the next of its answers, then with the last. Nothing it does reaches a network.
/// </summary>
internal sealed class StandIn : HttpMessageHandler
{
    // A test key's form, its secret made of one letter so that no scan takes it for a real one.
    internal const string Key = "xipsign_key_test_aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";

    // A connected app's access token for the specs, made of one letter for the same reason.
    internal const string Token = "stand-in-tttttttttttttttttttttttttttttttttttttttt";

    private readonly Answer[] answers;
    private readonly List<Sent> requests = new List<Sent>();

    public StandIn(params Answer[] answers)
    {
        this.answers = answers;
    }

    public StandIn(int status, string body = "")
        : this(new Answer(status, body))
    {
    }

    public IReadOnlyList<Sent> Requests
    {
        get
        {
            lock (requests)
            {
                return requests.ToList();
            }
        }
    }

    /// <summary>A client whose every request comes here, holding the key or what is given.</summary>
    public XipSignClient Client(string baseUrl = null, TimeSpan? timeout = null, string credential = Key) =>
        new XipSignClient(credential, baseUrl, timeout, this);

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var body = request.Content == null ? "" : await request.Content.ReadAsStringAsync(cancellationToken);
        Answer answer;
        lock (requests)
        {
            answer = answers[Math.Min(requests.Count, answers.Length - 1)];
            requests.Add(new Sent(request, body));
        }
        if (answer.Never)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
        }
        if (answer.Throws != null)
        {
            throw answer.Throws;
        }

        var response = new HttpResponseMessage((HttpStatusCode)answer.Status)
        {
            RequestMessage = request,
            Content = answer.Trickles
                ? new Trickle()
                : new StringContent(answer.Body, Encoding.UTF8, "application/json"),
        };
        if (answer.Location != null)
        {
            response.Headers.TryAddWithoutValidation("Location", answer.Location);
        }
        if (answer.RetryAfter != null)
        {
            response.Headers.TryAddWithoutValidation("Retry-After", answer.RetryAfter);
        }
        return response;
    }
}

/// <summary>
/// A body that keeps coming, a space every 20 milliseconds, for 5 seconds, long past any time a spec
/// gives a call: then it ends, so that a call it isn't cut off from fails its spec rather than
/// holding the run.
/// </summary>
internal sealed class Trickle : HttpContent
{
    private static readonly byte[] Space = { (byte)' ' };

    protected override Task SerializeToStreamAsync(Stream stream, TransportContext context) =>
        SerializeToStreamAsync(stream, context, CancellationToken.None);

    protected override async Task SerializeToStreamAsync(
        Stream stream, TransportContext context, CancellationToken cancellationToken)
    {
        var end = DateTime.UtcNow.AddSeconds(5);
        while (DateTime.UtcNow < end)
        {
            await Task.Delay(20, cancellationToken);
            await stream.WriteAsync(Space, cancellationToken);
        }
    }

    protected override bool TryComputeLength(out long length)
    {
        length = 0;
        return false;
    }
}
