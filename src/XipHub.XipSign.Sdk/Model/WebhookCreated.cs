/*
 * XipSign API
 *
 * The version of the OpenAPI document: 2026-09-26
 */


using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using FileParameter = XipHub.XipSign.Sdk.Client.FileParameter;
using OpenAPIDateConverter = XipHub.XipSign.Sdk.Client.OpenAPIDateConverter;

namespace XipHub.XipSign.Sdk.Model
{
    [DataContract(Name = "WebhookCreated")]
    public partial class WebhookCreated
    {
        [JsonConstructorAttribute]
        protected WebhookCreated()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public WebhookCreated(string id = default, string url = default, List<string> events = default, DateTimeOffset createdAt = default, string secret = default)
        {
            // to ensure "id" is required (not null)
            if (id == null)
            {
                throw new ArgumentNullException("id is a required property for WebhookCreated and cannot be null");
            }
            this.Id = id;
            // to ensure "url" is required (not null)
            if (url == null)
            {
                throw new ArgumentNullException("url is a required property for WebhookCreated and cannot be null");
            }
            this.Url = url;
            // to ensure "events" is required (not null)
            if (events == null)
            {
                throw new ArgumentNullException("events is a required property for WebhookCreated and cannot be null");
            }
            this.Events = events;
            this.CreatedAt = createdAt;
            this.Secret = secret;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Id { get; set; }

        [DataMember(Name = "url", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Url { get; set; }

        [DataMember(Name = "events", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always, ItemConverterType = typeof(XipHub.XipSign.Sdk.NoNullItems))]
        public List<string> Events { get; set; }

        [DataMember(Name = "created_at", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public DateTimeOffset CreatedAt { get; set; }

        [DataMember(Name = "secret", IsRequired = true, EmitDefaultValue = true)]
        public string Secret { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        /// <summary>
        /// The model as text, with Secret written as *. A log that takes the object apart, as
        /// Serilog's {@...} does, reads every property and writes Secret whole.
        /// </summary>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class WebhookCreated {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Url: ").Append(Url).Append("\n");
            sb.Append("  Events: ").Append(Events).Append("\n");
            sb.Append("  CreatedAt: ").Append(CreatedAt).Append("\n");
            sb.Append("  Secret: ").Append(Secret == null ? null : "*").Append("\n");
            sb.Append("  AdditionalProperties: ").Append(AdditionalProperties).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        public virtual string ToJson()
        {
            return Newtonsoft.Json.JsonConvert.SerializeObject(this, Newtonsoft.Json.Formatting.Indented);
        }

    }

}
