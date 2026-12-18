using System;

namespace XipHub.XipSign.Sdk
{
    /// <summary>
    /// What <c>XipSignClient.VerifyWebhook</c> throws where it refuses a request: one message, with
    /// <see cref="Reason"/> saying why.
    /// </summary>
    public sealed class WebhookVerificationException : Exception
    {
        internal WebhookVerificationException(WebhookVerificationReason reason)
            : base(Messages.WebhookUnverified)
        {
            Reason = reason;
        }

        /// <summary>Why the request wasn't taken.</summary>
        public WebhookVerificationReason Reason { get; }
    }

    /// <summary>Why <c>XipSignClient.VerifyWebhook</c> refused a request.</summary>
    public enum WebhookVerificationReason
    {
        /// <summary>No secret was given, or one isn't whsec_ and the base64 of a key.</summary>
        SecretInvalid,

        /// <summary>The tolerance given is less than 0.</summary>
        ToleranceInvalid,

        /// <summary>The request has no webhook-id, webhook-timestamp or webhook-signature.</summary>
        HeadersMissing,

        /// <summary>webhook-timestamp isn't a count of whole seconds.</summary>
        TimestampInvalid,

        /// <summary>webhook-timestamp is further from now than the tolerance.</summary>
        TimestampOutsideTolerance,

        /// <summary>The body, signed, isn't an event.</summary>
        BodyInvalid,

        /// <summary>No v1 signature in webhook-signature is the request's under any secret given.</summary>
        SignatureMismatch,
    }
}
