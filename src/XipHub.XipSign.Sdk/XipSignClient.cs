using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using XipHub.XipSign.Sdk.Api;
using XipHub.XipSign.Sdk.Client;
using XipHub.XipSign.Sdk.Model;
// The generated settings' type, whose name the class's own property takes inside it.
using ClientSettings = XipHub.XipSign.Sdk.Client.Configuration;

namespace XipHub.XipSign.Sdk
{
    /// <summary>
    /// Calls XipSign's API. Each request to the API carries your API key, or a connected app's
    /// access token, as <c>Authorization</c>, and <c>Xip-Version</c> with the version of the API the
    /// SDK is generated from. A call that makes something takes the caller's
    /// <c>Idempotency-Key</c>; the client makes up none.
    /// </summary>
    public sealed class XipSignClient : XipSignApi, IDisposable
    {
        private readonly HttpClient sending;

        /// <summary>Makes a client from your API key, or from a connected app's access token.</summary>
        /// <param name="apiKey">
        /// Your API key, or the access token of an app a person connected to their organization.
        /// </param>
        /// <param name="baseUrl">
        /// Where the API answers: https://api.xipsign.com unless you name another. Your key or token
        /// is sent to that address alone, over https, or over http on this machine.
        /// </param>
        /// <param name="timeout">How long a call waits for its answer: 120 seconds unless you say.</param>
        /// <param name="configure">
        /// Sets your proxy or certificates on the handler that sends each call. No redirect is
        /// followed, and over http no proxy is used.
        /// </param>
        /// <exception cref="ArgumentException">
        /// No key or token a request can carry is given, or the base URL is not https.
        /// </exception>
        public XipSignClient(
            string apiKey,
            string baseUrl = null,
            TimeSpan? timeout = null,
            Action<HttpClientHandler> configure = null)
            : this(Address(baseUrl ?? Origins.Production), apiKey, timeout, configure)
        {
        }

        // The specs' way in, with a stand-in for the network.
        internal XipSignClient(string apiKey, string baseUrl, TimeSpan? timeout, HttpMessageHandler sender)
            : this(Address(baseUrl ?? Origins.Production), apiKey, timeout ?? Config.Timeout, sender)
        {
        }

        private XipSignClient(Uri address, string apiKey, TimeSpan? timeout, Action<HttpClientHandler> configure)
            : this(address, apiKey, timeout ?? Config.Timeout, Sender(address, configure))
        {
        }

        private XipSignClient(Uri address, string apiKey, TimeSpan timeout, HttpMessageHandler sender)
            : this(Sending(address, apiKey, timeout, sender), Settings(address.OriginalString))
        {
        }

        private XipSignClient(HttpClient sending, ClientSettings settings)
            : base(sending, settings)
        {
            this.sending = sending;
            ExceptionFactory = Unsuccessful;
        }

        /// <summary>
        /// Answers the event a webhook carries, once its signature is XipSign's under one of your
        /// secrets and its webhook-timestamp is no further from now than five minutes, Standard
        /// Webhooks' tolerance.
        /// </summary>
        /// <param name="body">The request's body, as it came.</param>
        /// <param name="headers">The request's headers, their names in any case.</param>
        /// <param name="secrets">
        /// The webhook's signing secret, whsec_ and the rest, or each of them while you hold two.
        /// </param>
        /// <exception cref="WebhookVerificationException">
        /// The request isn't one XipSign signed with your secret, its time is too far from now, or a
        /// secret given can't be used.
        /// </exception>
        public static WebhookEvent VerifyWebhook(
            string body, IEnumerable<KeyValuePair<string, string>> headers, params string[] secrets)
        {
            return Webhooks.VerifyAt(DateTimeOffset.UtcNow, body, headers, Config.WebhookTolerance, secrets);
        }

        /// <summary>
        /// Answers the event a webhook carries, as the other VerifyWebhook does, with how far the
        /// request's webhook-timestamp may be from now, either way, in place of five minutes.
        /// </summary>
        /// <param name="body">The request's body, as it came.</param>
        /// <param name="headers">The request's headers, their names in any case.</param>
        /// <param name="tolerance">
        /// How far the request's webhook-timestamp may be from now, either way, in whole seconds: 0
        /// or more.
        /// </param>
        /// <param name="secrets">
        /// The webhook's signing secret, whsec_ and the rest, or each of them while you hold two.
        /// </param>
        /// <exception cref="WebhookVerificationException">
        /// The request isn't one XipSign signed with your secret, its time is too far from now, or a
        /// secret or the tolerance given can't be used.
        /// </exception>
        public static WebhookEvent VerifyWebhook(
            string body,
            IEnumerable<KeyValuePair<string, string>> headers,
            TimeSpan tolerance,
            params string[] secrets)
        {
            return Webhooks.VerifyAt(DateTimeOffset.UtcNow, body, headers, tolerance, secrets);
        }

        // How long a call waits for its answer, for the specs.
        internal TimeSpan CallTimeout => sending.Timeout;

        /// <summary>Closes the client's connections. No call can be made after it.</summary>
        // The generated class's own closes only a connection it made itself, and this one is ours.
        public new void Dispose()
        {
            sending.Dispose();
        }

        // The generator's own throws only from 400, so a redirect, which nothing follows, would be
        // read as an answer. Every answer that isn't a success is thrown.
        private static Exception Unsuccessful(string method, IApiResponse response)
        {
            var status = (int)response.StatusCode;
            return status >= 200 && status < 300 ? null : Refusals.Thrown(method, response);
        }

        // The handler that sends each call, as the caller sets it, then made to follow no redirect
        // and, over http, to use no proxy: a proxy, the caller's, the host app's
        // HttpClient.DefaultProxy or one the environment names, would be handed the key in the
        // clear, since .NET passes this machine's addresses to it too. Over https a proxy carries
        // only the encrypted tunnel.
        private static HttpClientHandler Sender(Uri address, Action<HttpClientHandler> configure)
        {
            var handler = new HttpClientHandler();
            configure?.Invoke(handler);
            handler.AllowAutoRedirect = false;
            if (address.Scheme == Uri.UriSchemeHttp)
            {
                handler.UseProxy = false;
            }
            return handler;
        }

        // Where a client calls, one slash at its end gone: https, or http on this machine, by its
        // name or a loopback address written out, so that no name is looked up.
        private static Uri Address(string baseUrl)
        {
            var given = baseUrl.EndsWith("/", StringComparison.Ordinal)
                ? baseUrl.Substring(0, baseUrl.Length - 1)
                : baseUrl;
            if (!Uri.TryCreate(given, UriKind.Absolute, out var address) || string.IsNullOrEmpty(address.Host))
            {
                throw new ArgumentException(Messages.NotHttps);
            }
            var local = address.Host == "localhost"
                || address.Host == "[::1]"
                || Regex.IsMatch(address.Host, @"\A127(\.[0-9]{1,3}){3}\z");
            if (address.Scheme != Uri.UriSchemeHttps && !(local && address.Scheme == Uri.UriSchemeHttp))
            {
                throw new ArgumentException(Messages.NotHttps);
            }
            return address;
        }

        // The client that sends each call, its key held by the signer alone. A key is printable
        // ASCII with no space, whole: .NET's own refusal of a header would quote the value, the key
        // with it.
        private static HttpClient Sending(Uri address, string apiKey, TimeSpan timeout, HttpMessageHandler sender)
        {
            if (string.IsNullOrEmpty(apiKey) || apiKey.Any(character => character < '!' || character > '~'))
            {
                throw new ArgumentException(Messages.ApiKeyMissing);
            }
            return new HttpClient(new Signer(address.GetLeftPart(UriPartial.Authority), apiKey, sender))
            {
                Timeout = timeout,
            };
        }

        // A call is timed by its HttpClient alone, whose timeout says it was one, so the generated
        // client times nothing of its own.
        private static ClientSettings Settings(string basePath)
        {
            var settings = new ClientSettings
            {
                BasePath = basePath,
                Timeout = System.Threading.Timeout.InfiniteTimeSpan,
                UserAgent = "xipsign-dotnet/" + ClientSettings.Version,
            };
            settings.DefaultHeaders["Xip-Version"] = ApiVersion.Value;
            return settings;
        }
    }
}
