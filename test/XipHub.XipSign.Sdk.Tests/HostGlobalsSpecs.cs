using System;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace XipHub.XipSign.Sdk.Tests;

// What a host app sets for its whole process, which the specs in this collection set and put back:
// they run alone, after every other spec, so that no other spec runs under what they set.
[CollectionDefinition(nameof(HostGlobals), DisableParallelization = true)]
public class HostGlobals
{
}

// What a host app sets for its whole process reaches nothing the SDK sends: over http no proxy is
// used, its own included, so that none is handed the key in the clear.
[Collection(nameof(HostGlobals))]
public class HostGlobalsSpecs
{
    private const string Id = ContractSpecs.Id;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    private static string EnvelopeBody => Contract.Load().Example("getEnvelope");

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
