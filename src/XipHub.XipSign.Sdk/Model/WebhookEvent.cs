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
    [DataContract(Name = "WebhookEvent")]
    public partial class WebhookEvent
    {
        [JsonConstructorAttribute]
        protected WebhookEvent()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        /// <param name="recipientId">The recipient whose turn the event tells of: recipient.signed, recipient.approved and recipient.handed_off each carry one, in their data. The event's data holds it too, among its AdditionalProperties.</param>
        public WebhookEvent(string id = default, string type = default, string apiVersion = default, DateTimeOffset createdAt = default, Envelope data = default, string recipientId = default)
        {
            // to ensure "id" is required (not null)
            if (id == null)
            {
                throw new ArgumentNullException("id is a required property for WebhookEvent and cannot be null");
            }
            this.Id = id;
            // to ensure "type" is required (not null)
            if (type == null)
            {
                throw new ArgumentNullException("type is a required property for WebhookEvent and cannot be null");
            }
            this.Type = type;
            // to ensure "apiVersion" is required (not null)
            if (apiVersion == null)
            {
                throw new ArgumentNullException("apiVersion is a required property for WebhookEvent and cannot be null");
            }
            this.ApiVersion = apiVersion;
            this.CreatedAt = createdAt;
            // to ensure "data" is required (not null)
            if (data == null)
            {
                throw new ArgumentNullException("data is a required property for WebhookEvent and cannot be null");
            }
            this.Data = data;
            this.RecipientId = recipientId;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Id { get; set; }

        [DataMember(Name = "type", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Type { get; set; }

        [DataMember(Name = "api_version", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string ApiVersion { get; set; }

        [DataMember(Name = "created_at", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public DateTimeOffset CreatedAt { get; set; }

        [DataMember(Name = "data", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public Envelope Data { get; set; }

        /// <summary>
        /// The recipient whose turn the event tells of: recipient.signed, recipient.approved and recipient.handed_off each carry one, in their data. The event's data holds it too, among its AdditionalProperties.
        /// </summary>
        /// <value>The recipient whose turn the event tells of: recipient.signed, recipient.approved and recipient.handed_off each carry one, in their data. The event's data holds it too, among its AdditionalProperties.</value>
        [DataMember(Name = "recipient_id", EmitDefaultValue = false)]
        [JsonProperty(Required = Required.DisallowNull, DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string RecipientId { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class WebhookEvent {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  ApiVersion: ").Append(ApiVersion).Append("\n");
            sb.Append("  CreatedAt: ").Append(CreatedAt).Append("\n");
            sb.Append("  Data: ").Append(Data).Append("\n");
            sb.Append("  RecipientId: ").Append(RecipientId).Append("\n");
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
