/*
 * XipSign API
 *
 * The version of the OpenAPI document: 2026-09-26
 */


using Polly;
using System.Net.Http;

namespace XipHub.XipSign.Sdk.Client
{
    /// <summary>
    /// Configuration class to set the polly retry policies to be applied to the requests.
    /// </summary>
    public static class RetryConfiguration
    {
        public static ISyncPolicy<HttpResponseMessage> RetryPolicy { get; set; }

        public static IAsyncPolicy<HttpResponseMessage> AsyncRetryPolicy { get; set; }
    }
}
