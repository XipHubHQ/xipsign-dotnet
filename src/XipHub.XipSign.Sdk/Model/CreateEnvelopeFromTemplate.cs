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
    [DataContract(Name = "CreateEnvelopeFromTemplate")]
    public partial class CreateEnvelopeFromTemplate
    {
        [JsonConstructorAttribute]
        protected CreateEnvelopeFromTemplate()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public CreateEnvelopeFromTemplate(string title = default, List<CreateEnvelopeFromTemplateRecipientsInner> recipients = default, DateTimeOffset expiresAt = default)
        {
            // to ensure "title" is required (not null)
            if (title == null)
            {
                throw new ArgumentNullException("title is a required property for CreateEnvelopeFromTemplate and cannot be null");
            }
            this.Title = title;
            // to ensure "recipients" is required (not null)
            if (recipients == null)
            {
                throw new ArgumentNullException("recipients is a required property for CreateEnvelopeFromTemplate and cannot be null");
            }
            this.Recipients = recipients;
            this.ExpiresAt = expiresAt;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "title", IsRequired = true, EmitDefaultValue = true)]
        public string Title { get; set; }

        [DataMember(Name = "recipients", IsRequired = true, EmitDefaultValue = true)]
        public List<CreateEnvelopeFromTemplateRecipientsInner> Recipients { get; set; }

        [DataMember(Name = "expires_at", IsRequired = true, EmitDefaultValue = true)]
        public DateTimeOffset ExpiresAt { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreateEnvelopeFromTemplate {\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  Recipients: ").Append(Recipients).Append("\n");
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
