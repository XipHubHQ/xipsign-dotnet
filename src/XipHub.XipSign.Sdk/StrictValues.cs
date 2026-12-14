using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace XipHub.XipSign.Sdk
{
    // Reads a string, a boolean, a whole number or a time only from JSON's value of that kind, where
    // Json.NET would take one kind as another: a number or a boolean as a string, "true" or 1 as a
    // boolean, "12", true or 1.5 as a whole number, and any text DateTimeOffset.Parse takes, such as
    // "12/14/2026", as a time. A time is RFC 3339's date-time, as the API writes one. A value of
    // another kind is refused, so that the answer holding it can't be read. Each is written as
    // Json.NET writes a value of its type.
    internal sealed class StrictValues : JsonConverter
    {
        // RFC 3339's date-time: "T" and "Z" in either case, a fraction of any length, and an offset
        // in hours and minutes.
        private static readonly Regex Instant = new Regex(
            @"\A([0-9]{4})-([0-9]{2})-([0-9]{2})[Tt]([0-9]{2}):([0-9]{2}):([0-9]{2})(?:\.([0-9]+))?(?:[Zz]|([+-])([0-9]{2}):([0-9]{2}))\z",
            RegexOptions.CultureInvariant);

        public override bool CanConvert(Type objectType)
        {
            var type = Nullable.GetUnderlyingType(objectType) ?? objectType;
            return type == typeof(string)
                || type == typeof(bool)
                || type == typeof(long)
                || type == typeof(int)
                || type == typeof(DateTimeOffset);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var type = Nullable.GetUnderlyingType(objectType) ?? objectType;
            var value = reader.Value;
            switch (reader.TokenType)
            {
                // A null is read where the type takes one, a string or a nullable value: whether the
                // member may be null is the model's to say.
                case JsonToken.Null when !objectType.IsValueType || type != objectType:
                    return null;
                case JsonToken.String when type == typeof(string):
                    return value;
                case JsonToken.String when type == typeof(DateTimeOffset):
                    return Time((string)value);
                case JsonToken.Boolean when type == typeof(bool):
                    return value;
                case JsonToken.Integer when type == typeof(long) && value is long whole:
                    return whole;
                case JsonToken.Integer when type == typeof(int) && value is long small
                    && small >= int.MinValue && small <= int.MaxValue:
                    return (int)small;
                default:
                    throw Refused();
            }
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            writer.WriteValue(value);
        }

        // The instant an RFC 3339 date-time names, at its offset, its fraction kept to the tenth of a
        // microsecond. Refused where the text is in another form or names no instant, as February 30.
        private static DateTimeOffset Time(string text)
        {
            var parts = Instant.Match(text);
            if (!parts.Success)
            {
                throw Refused();
            }
            int Part(int group) => int.Parse(parts.Groups[group].Value, NumberStyles.None, CultureInfo.InvariantCulture);
            var offset = TimeSpan.Zero;
            if (parts.Groups[8].Success)
            {
                if (Part(10) > 59)
                {
                    throw Refused();
                }
                offset = new TimeSpan(Part(9), Part(10), 0);
                if (parts.Groups[8].Value == "-")
                {
                    offset = offset.Negate();
                }
            }
            var fraction = parts.Groups[7].Value;
            var ticks = fraction.Length == 0
                ? 0
                : long.Parse(
                    fraction.Length > 7 ? fraction.Substring(0, 7) : fraction.PadRight(7, '0'),
                    NumberStyles.None,
                    CultureInfo.InvariantCulture);
            try
            {
                return new DateTimeOffset(Part(1), Part(2), Part(3), Part(4), Part(5), Part(6), offset).AddTicks(ticks);
            }
            catch (ArgumentException)
            {
                throw Refused();
            }
        }

        // The words are the call's, since a value refused leaves an answer that can't be read; no
        // caller sees them, as the SDK reads each answer, refusal and event as nothing where it fails.
        private static JsonSerializationException Refused() =>
            new JsonSerializationException(Messages.AnswerUnreadable);
    }
}
