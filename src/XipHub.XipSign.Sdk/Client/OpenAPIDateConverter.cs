/*
 * XipSign API
 *
 * The version of the OpenAPI document: 2026-09-26
 */

using Newtonsoft.Json.Converters;

namespace XipHub.XipSign.Sdk.Client
{
    /// <summary>
    /// Formatter for 'date' openapi formats ss defined by full-date - RFC3339
    /// </summary>
    public class OpenAPIDateConverter : IsoDateTimeConverter
    {
        public OpenAPIDateConverter()
        {
            // full-date   = date-fullyear "-" date-month "-" date-mday
            DateTimeFormat = "yyyy-MM-dd";
        }
    }
}
