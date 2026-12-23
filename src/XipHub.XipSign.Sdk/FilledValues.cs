using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using XipHub.XipSign.Sdk.Model;

namespace XipHub.XipSign.Sdk
{
    // How a value a signing request shows as filled in is read and written. It is one of several
    // kinds, each with members of its own, as FilledKinds has them from the document. A known kind
    // is held to its members, each there, none null and each of its JSON type, a day as yyyy-mm-dd.
    // A kind the document doesn't name, as one added later, is read by its kind alone, since its
    // members may bear the names of a known kind's with another type. Every member the kind doesn't
    // name is kept in AdditionalProperties, as it came.
    internal sealed class FilledValues : JsonConverter
    {
        private const string DayFormat = "yyyy-MM-dd";

        // A day as the API writes one.
        private static readonly Regex DayForm =
            new Regex(@"\A[0-9]{4}-[0-9]{2}-[0-9]{2}\z", RegexOptions.CultureInvariant);

        public override bool CanConvert(Type objectType) => objectType == typeof(SigningRequestFilledInnerValue);

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType != JsonToken.StartObject)
            {
                throw Json.Refused();
            }
            var value = JObject.Load(reader);
            var kind = Text(value["kind"]);
            var own = FilledKinds.Members.TryGetValue(kind, out var members) ? members : Array.Empty<string>();
            var read = new SigningRequestFilledInnerValue(kind);
            foreach (var name in own)
            {
                var held = value[name];
                switch (name)
                {
                    case "text":
                        read.Text = Text(held);
                        break;
                    case "day":
                        read.Day = Day(Text(held));
                        break;
                    case "checked":
                        read.Checked = Tick(held);
                        break;
                    case "name":
                        read.Name = Text(held);
                        break;
                    case "mark_sha256":
                        read.MarkSha256 = Text(held);
                        break;
                    case "signer":
                        read.Signer = Signer(held, serializer);
                        break;
                    default:
                        throw Json.Refused();
                }
            }
            foreach (var member in value.Properties())
            {
                if (member.Name != "kind" && Array.IndexOf(own, member.Name) < 0)
                {
                    read.AdditionalProperties[member.Name] =
                        member.Value is JValue plain ? plain.Value : (object)member.Value;
                }
            }
            return read;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var filled = (SigningRequestFilledInnerValue)value;
            writer.WriteStartObject();
            Write(writer, "kind", filled.Kind, serializer);
            Write(writer, "text", filled.Text, serializer);
            Write(writer, "day", filled.Day?.ToString(DayFormat, CultureInfo.InvariantCulture), serializer);
            Write(writer, "checked", filled.Checked, serializer);
            Write(writer, "name", filled.Name, serializer);
            Write(writer, "mark_sha256", filled.MarkSha256, serializer);
            Write(writer, "signer", filled.Signer, serializer);
            foreach (var member in filled.AdditionalProperties)
            {
                writer.WritePropertyName(member.Key);
                serializer.Serialize(writer, member.Value);
            }
            writer.WriteEndObject();
        }

        private static void Write(JsonWriter writer, string name, object member, JsonSerializer serializer)
        {
            if (member != null)
            {
                writer.WritePropertyName(name);
                serializer.Serialize(writer, member);
            }
        }

        private static string Text(JToken held) =>
            held != null && held.Type == JTokenType.String ? (string)held : throw Json.Refused();

        private static bool Tick(JToken held) =>
            held != null && held.Type == JTokenType.Boolean ? (bool)held : throw Json.Refused();

        private static DateTime Day(string text) =>
            DayForm.IsMatch(text)
                && DateTime.TryParseExact(text, DayFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var day)
                ? day
                : throw Json.Refused();

        private static SigningRequestFilledInnerValueSigner Signer(JToken held, JsonSerializer serializer) =>
            held != null && held.Type == JTokenType.Object
                ? held.ToObject<SigningRequestFilledInnerValueSigner>(serializer)
                : throw Json.Refused();
    }
}

namespace XipHub.XipSign.Sdk.Model
{
    // Read and written by its kind (FilledValues).
    [JsonConverter(typeof(FilledValues))]
    public partial class SigningRequestFilledInnerValue
    {
    }
}
