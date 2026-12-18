using System;
using Newtonsoft.Json;

namespace XipHub.XipSign.Sdk
{
    // Reads each item of a list as a value of the item's type is read, and refuses a null, or
    // JavaScript's undefined, which Json.NET reads as one, where Json.NET would put either in the
    // list. A model names it for each list whose items the API's document doesn't let be null
    // (scripts/answers.jq, scripts/required.awk), so that an answer holding a null item can't be
    // read. Each item is written as Json.NET writes a value of its type.
    internal sealed class NoNullItems : JsonConverter
    {
        // Chosen for no type: a list names it for its items alone.
        public override bool CanConvert(Type objectType) => false;

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null || reader.TokenType == JsonToken.Undefined)
            {
                throw Json.Refused();
            }
            return serializer.Deserialize(reader, objectType);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            serializer.Serialize(writer, value);
        }
    }
}
