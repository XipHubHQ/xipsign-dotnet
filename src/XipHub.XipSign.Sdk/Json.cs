using System;
using System.Globalization;
using System.IO;
using System.Text;
using Newtonsoft.Json;

namespace XipHub.XipSign.Sdk
{
    // How the SDK reads and writes JSON: by the settings given alone, where JsonConvert would start
    // from the host app's JsonConvert.DefaultSettings, whose date format would write a time the API
    // refuses and whose handling of members would refuse an answer that gains one. The generated
    // client reads each answer and writes each body here, and the SDK's own code reads a refusal or
    // an event here, by the model's members, a list's item null only where the API's document
    // lets it be (NoNullItems), a value only of its own kind (StrictValues) and a string that looks
    // like a time staying the string it came as.
    internal static class Json
    {
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            DateParseHandling = DateParseHandling.None,
            Converters = { new StrictValues() },
        };

        // What a converter throws for a value its member or its list doesn't take. The words are
        // the call's, since a value refused leaves an answer that can't be read; no caller sees
        // them, as the SDK reads each answer, refusal and event as nothing where it fails.
        internal static JsonSerializationException Refused() =>
            new JsonSerializationException(Messages.AnswerUnreadable);

        // The model text holds, or null where it holds none.
        internal static T Read<T>(string text)
            where T : class
        {
            return Read(text, typeof(T), Settings) as T;
        }

        // What text holds as type, read by settings alone, or null where it holds none or holds
        // more after it: nothing of what failed is kept, since it may quote the text.
        internal static object Read(string text, Type type, JsonSerializerSettings settings)
        {
            if (text == null)
            {
                return null;
            }
            try
            {
                var serializer = JsonSerializer.Create(settings);
                serializer.CheckAdditionalContent = true;
                using (var reader = new JsonTextReader(new StringReader(text)))
                {
                    return serializer.Deserialize(reader, type);
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        // value as JSON, written by settings alone as JsonConvert.SerializeObject writes it.
        internal static string Write(object value, JsonSerializerSettings settings)
        {
            var serializer = JsonSerializer.Create(settings);
            var written = new StringWriter(new StringBuilder(256), CultureInfo.InvariantCulture);
            using (var writer = new JsonTextWriter(written))
            {
                writer.Formatting = serializer.Formatting;
                serializer.Serialize(writer, value);
            }
            return written.ToString();
        }
    }
}
