using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using XipHub.XipSign.Sdk.Model;

namespace XipHub.XipSign.Sdk
{
    // The check that a webhook came from XipSign: Standard Webhooks' v1 signature, the base64
    // HMAC-SHA256, under your signing secret, of the request's webhook-id, a dot, its
    // webhook-timestamp, a dot and its body as it came. Each signature is compared in fixed time.
    // testdata/webhooks.json holds the cases it is held to, which XipSign's other SDKs read as they
    // are.
    internal static class Webhooks
    {
        // What a signing secret starts with, before the base64 of its key.
        private const string SecretPrefix = "whsec_";

        // The version of the scheme each signature this check takes starts with.
        private const string SignatureVersion = "v1";

        // A webhook-timestamp's form: whole seconds, in digits alone.
        private static readonly Regex TimestampForm = new Regex(@"\A[0-9]+\z", RegexOptions.CultureInvariant);

        // Standard base64, padded.
        private static readonly Regex Base64Form =
            new Regex(@"\A[A-Za-z0-9+/]*={0,2}\z", RegexOptions.CultureInvariant);

        // The check, at the instant now: the secrets, the tolerance, the headers, the timestamp and
        // how far it is from now, the signature, then the event, in that order, each refusal its
        // reason.
        internal static WebhookEvent VerifyAt(
            DateTimeOffset now,
            string body,
            IEnumerable<KeyValuePair<string, string>> headers,
            TimeSpan tolerance,
            string[] secrets)
        {
            var keys = KeysOf(secrets);
            if (keys == null)
            {
                throw new WebhookVerificationException(WebhookVerificationReason.SecretInvalid);
            }
            if (tolerance < TimeSpan.Zero)
            {
                throw new WebhookVerificationException(WebhookVerificationReason.ToleranceInvalid);
            }
            var id = HeaderOf(headers, "webhook-id");
            var timestamp = HeaderOf(headers, "webhook-timestamp");
            var signatures = HeaderOf(headers, "webhook-signature");
            if (id.Length == 0 || timestamp.Length == 0 || signatures.Length == 0)
            {
                throw new WebhookVerificationException(WebhookVerificationReason.HeadersMissing);
            }
            if (!TimestampForm.IsMatch(timestamp))
            {
                throw new WebhookVerificationException(WebhookVerificationReason.TimestampInvalid);
            }
            // A count of seconds past a long's is digits too, and as far from now as a count can be.
            long seconds;
            if (!long.TryParse(timestamp, NumberStyles.None, CultureInfo.InvariantCulture, out seconds)
                || Distance(now.ToUnixTimeSeconds(), seconds) > tolerance.Ticks / TimeSpan.TicksPerSecond)
            {
                throw new WebhookVerificationException(WebhookVerificationReason.TimestampOutsideTolerance);
            }
            var signed = Encoding.UTF8.GetBytes(id + "." + timestamp + "." + (body ?? ""));
            if (!SignedByAny(keys, signatures, signed))
            {
                throw new WebhookVerificationException(WebhookVerificationReason.SignatureMismatch);
            }
            var read = Json.Read<WebhookEvent>(body);
            if (read == null)
            {
                throw new WebhookVerificationException(WebhookVerificationReason.BodyInvalid);
            }
            read.RecipientId = RecipientOf(body);
            return read;
        }

        // The recipient an event of a recipient's turn names in its data, or null where the data
        // names none: the event is taken whatever its data holds there.
        private static string RecipientOf(string body)
        {
            var recipient = Json.Read<JObject>(body)?["data"]?["recipient_id"];
            return recipient != null && recipient.Type == JTokenType.String ? (string)recipient : null;
        }

        // How far apart two counts of seconds are, either way. Neither is below 0, so neither the
        // difference nor its negation runs past a long.
        private static long Distance(long first, long second)
        {
            var distance = first - second;
            return distance < 0 ? -distance : distance;
        }

        // The HMAC key of each secret given, or null where none is given or one isn't whsec_ and the
        // base64 of a key.
        private static List<byte[]> KeysOf(string[] secrets)
        {
            if (secrets == null || secrets.Length == 0)
            {
                return null;
            }
            var keys = new List<byte[]>(secrets.Length);
            foreach (var secret in secrets)
            {
                if (secret == null || !secret.StartsWith(SecretPrefix, StringComparison.Ordinal))
                {
                    return null;
                }
                var key = Base64Bytes(secret.Substring(SecretPrefix.Length));
                if (key == null || key.Length == 0)
                {
                    return null;
                }
                keys.Add(key);
            }
            return keys;
        }

        // A header's values, by its name in any case, joined by spaces, or "" where the request has
        // none: each name is matched in any case, in the order of the names as written, and each
        // name's values in the order given.
        private static string HeaderOf(IEnumerable<KeyValuePair<string, string>> headers, string name)
        {
            if (headers == null)
            {
                return "";
            }
            var values = headers
                .Where(header => string.Equals(header.Key, name, StringComparison.OrdinalIgnoreCase))
                .OrderBy(header => header.Key, StringComparer.Ordinal)
                .Select(header => header.Value ?? "");
            return string.Join(" ", values);
        }

        // Whether any v1 signature in the header is the HMAC of signed under any of the keys.
        private static bool SignedByAny(List<byte[]> keys, string header, byte[] signed)
        {
            foreach (var entry in header.Split(' '))
            {
                var comma = entry.IndexOf(',');
                if (comma < 0 || entry.Substring(0, comma) != SignatureVersion)
                {
                    continue;
                }
                var signature = Base64Bytes(entry.Substring(comma + 1));
                if (signature == null)
                {
                    continue;
                }
                foreach (var key in keys)
                {
                    using (var mac = new HMACSHA256(key))
                    {
                        if (Same(mac.ComputeHash(signed), signature))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        // The bytes text holds in standard, padded base64, or null where it isn't.
        private static byte[] Base64Bytes(string text)
        {
            if (text.Length % 4 != 0 || !Base64Form.IsMatch(text))
            {
                return null;
            }
            try
            {
                return Convert.FromBase64String(text);
            }
            catch (FormatException)
            {
                return null;
            }
        }

        // Whether two byte strings are the same, in a time that depends on their length alone, as
        // .NET's own CryptographicOperations.FixedTimeEquals, which netstandard2.0 lacks, compares.
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        private static bool Same(byte[] left, byte[] right)
        {
            if (left.Length != right.Length)
            {
                return false;
            }
            var differ = 0;
            for (var index = 0; index < left.Length; index++)
            {
                differ |= left[index] ^ right[index];
            }
            return differ == 0;
        }
    }
}
