using System;
using Newtonsoft.Json;

namespace XipHub.XipSign.Sdk
{
    // How the SDK's own code reads a refusal or an event, as the generated client reads an answer: by
    // the model's members, a string that looks like a time staying the string it came as.
    internal static class Json
    {
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            DateParseHandling = DateParseHandling.None,
        };

        // The model text holds, or null where it holds none: nothing of what failed is kept, since
        // it may quote the text.
        internal static T Read<T>(string text)
            where T : class
        {
            if (text == null)
            {
                return null;
            }
            try
            {
                return JsonConvert.DeserializeObject<T>(text, Settings);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
