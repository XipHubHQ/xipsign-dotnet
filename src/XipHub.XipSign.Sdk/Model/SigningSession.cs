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
    [DataContract(Name = "SigningSession")]
    public partial class SigningSession
    {
        [JsonConstructorAttribute]
        protected SigningSession()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public SigningSession(string id = default, string envelopeId = default, string recipientId = default, string origin = default, string embedUrl = default, DateTimeOffset expiresAt = default)
        {
            // to ensure "id" is required (not null)
            if (id == null)
            {
                throw new ArgumentNullException("id is a required property for SigningSession and cannot be null");
            }
            this.Id = id;
            // to ensure "envelopeId" is required (not null)
            if (envelopeId == null)
            {
                throw new ArgumentNullException("envelopeId is a required property for SigningSession and cannot be null");
            }
            this.EnvelopeId = envelopeId;
            // to ensure "recipientId" is required (not null)
            if (recipientId == null)
            {
                throw new ArgumentNullException("recipientId is a required property for SigningSession and cannot be null");
            }
            this.RecipientId = recipientId;
            // to ensure "origin" is required (not null)
            if (origin == null)
            {
                throw new ArgumentNullException("origin is a required property for SigningSession and cannot be null");
            }
            this.Origin = origin;
            this.EmbedUrl = embedUrl;
            this.ExpiresAt = expiresAt;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Id { get; set; }

        [DataMember(Name = "envelope_id", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string EnvelopeId { get; set; }

        [DataMember(Name = "recipient_id", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string RecipientId { get; set; }

        [DataMember(Name = "origin", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Origin { get; set; }

        [DataMember(Name = "embed_url", IsRequired = true, EmitDefaultValue = true)]
        public string EmbedUrl { get; set; }

        [DataMember(Name = "expires_at", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public DateTimeOffset ExpiresAt { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        /// <summary>
        /// The model as text, with EmbedUrl written as *. A log that takes the object apart, as
        /// Serilog's {@...} does, reads every property and writes EmbedUrl whole.
        /// </summary>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SigningSession {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  EnvelopeId: ").Append(EnvelopeId).Append("\n");
            sb.Append("  RecipientId: ").Append(RecipientId).Append("\n");
            sb.Append("  Origin: ").Append(Origin).Append("\n");
            sb.Append("  EmbedUrl: ").Append(EmbedUrl == null ? null : "*").Append("\n");
            sb.Append("  ExpiresAt: ").Append(ExpiresAt).Append("\n");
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
