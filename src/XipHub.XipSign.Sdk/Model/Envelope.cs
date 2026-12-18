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
    [DataContract(Name = "Envelope")]
    public partial class Envelope
    {
        [JsonConstructorAttribute]
        protected Envelope()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public Envelope(string id = default, string title = default, string status = default, EnvelopeSealFailure sealFailure = default, EnvelopeSealedCopy sealedCopy = default, string routing = default, DateTimeOffset createdAt = default, DateTimeOffset expiresAt = default, List<EnvelopeDocumentsInner> documents = default, List<EnvelopeRecipientsInner> recipients = default)
        {
            // to ensure "id" is required (not null)
            if (id == null)
            {
                throw new ArgumentNullException("id is a required property for Envelope and cannot be null");
            }
            this.Id = id;
            // to ensure "title" is required (not null)
            if (title == null)
            {
                throw new ArgumentNullException("title is a required property for Envelope and cannot be null");
            }
            this.Title = title;
            // to ensure "status" is required (not null)
            if (status == null)
            {
                throw new ArgumentNullException("status is a required property for Envelope and cannot be null");
            }
            this.Status = status;
            this.SealFailure = sealFailure;
            this.SealedCopy = sealedCopy;
            // to ensure "routing" is required (not null)
            if (routing == null)
            {
                throw new ArgumentNullException("routing is a required property for Envelope and cannot be null");
            }
            this.Routing = routing;
            this.CreatedAt = createdAt;
            this.ExpiresAt = expiresAt;
            // to ensure "documents" is required (not null)
            if (documents == null)
            {
                throw new ArgumentNullException("documents is a required property for Envelope and cannot be null");
            }
            this.Documents = documents;
            // to ensure "recipients" is required (not null)
            if (recipients == null)
            {
                throw new ArgumentNullException("recipients is a required property for Envelope and cannot be null");
            }
            this.Recipients = recipients;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Id { get; set; }

        [DataMember(Name = "title", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Title { get; set; }

        [DataMember(Name = "status", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Status { get; set; }

        [DataMember(Name = "seal_failure", IsRequired = true, EmitDefaultValue = true)]
        public EnvelopeSealFailure SealFailure { get; set; }

        [DataMember(Name = "sealed_copy", IsRequired = true, EmitDefaultValue = true)]
        public EnvelopeSealedCopy SealedCopy { get; set; }

        [DataMember(Name = "routing", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Routing { get; set; }

        [DataMember(Name = "created_at", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public DateTimeOffset CreatedAt { get; set; }

        [DataMember(Name = "expires_at", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public DateTimeOffset ExpiresAt { get; set; }

        [DataMember(Name = "documents", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always, ItemConverterType = typeof(XipHub.XipSign.Sdk.NoNullItems))]
        public List<EnvelopeDocumentsInner> Documents { get; set; }

        [DataMember(Name = "recipients", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always, ItemConverterType = typeof(XipHub.XipSign.Sdk.NoNullItems))]
        public List<EnvelopeRecipientsInner> Recipients { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class Envelope {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  SealFailure: ").Append(SealFailure).Append("\n");
            sb.Append("  SealedCopy: ").Append(SealedCopy).Append("\n");
            sb.Append("  Routing: ").Append(Routing).Append("\n");
            sb.Append("  CreatedAt: ").Append(CreatedAt).Append("\n");
            sb.Append("  ExpiresAt: ").Append(ExpiresAt).Append("\n");
            sb.Append("  Documents: ").Append(Documents).Append("\n");
            sb.Append("  Recipients: ").Append(Recipients).Append("\n");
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
