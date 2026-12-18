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
    [DataContract(Name = "CreateEnvelope")]
    public partial class CreateEnvelope
    {
        [JsonConstructorAttribute]
        protected CreateEnvelope()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public CreateEnvelope(string title = default, List<CreateEnvelopeDocumentsInner> documents = default, List<CreateEnvelopeRecipientsInner> recipients = default, string routing = @"in_order", List<CreateEnvelopeFieldsInner> fields = default, DateTimeOffset expiresAt = default)
        {
            // to ensure "title" is required (not null)
            if (title == null)
            {
                throw new ArgumentNullException("title is a required property for CreateEnvelope and cannot be null");
            }
            this.Title = title;
            // to ensure "documents" is required (not null)
            if (documents == null)
            {
                throw new ArgumentNullException("documents is a required property for CreateEnvelope and cannot be null");
            }
            this.Documents = documents;
            // to ensure "recipients" is required (not null)
            if (recipients == null)
            {
                throw new ArgumentNullException("recipients is a required property for CreateEnvelope and cannot be null");
            }
            this.Recipients = recipients;
            this.ExpiresAt = expiresAt;
            // use default value if no "routing" provided
            this.Routing = routing ?? @"in_order";
            this.Fields = fields;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "title", IsRequired = true, EmitDefaultValue = true)]
        public string Title { get; set; }

        [DataMember(Name = "documents", IsRequired = true, EmitDefaultValue = true)]
        public List<CreateEnvelopeDocumentsInner> Documents { get; set; }

        [DataMember(Name = "recipients", IsRequired = true, EmitDefaultValue = true)]
        public List<CreateEnvelopeRecipientsInner> Recipients { get; set; }

        [DataMember(Name = "routing", EmitDefaultValue = false)]
        public string Routing { get; set; }

        [DataMember(Name = "fields", EmitDefaultValue = false)]
        public List<CreateEnvelopeFieldsInner> Fields { get; set; }

        [DataMember(Name = "expires_at", IsRequired = true, EmitDefaultValue = true)]
        public DateTimeOffset ExpiresAt { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreateEnvelope {\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  Documents: ").Append(Documents).Append("\n");
            sb.Append("  Recipients: ").Append(Recipients).Append("\n");
            sb.Append("  Routing: ").Append(Routing).Append("\n");
            sb.Append("  Fields: ").Append(Fields).Append("\n");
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
