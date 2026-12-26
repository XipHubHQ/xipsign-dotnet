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
    [DataContract(Name = "Signed")]
    public partial class Signed
    {
        [JsonConstructorAttribute]
        protected Signed()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public Signed(string recipientStatus = default, string envelopeStatus = default, DateTimeOffset signedAt = default)
        {
            // to ensure "recipientStatus" is required (not null)
            if (recipientStatus == null)
            {
                throw new ArgumentNullException("recipientStatus is a required property for Signed and cannot be null");
            }
            this.RecipientStatus = recipientStatus;
            // to ensure "envelopeStatus" is required (not null)
            if (envelopeStatus == null)
            {
                throw new ArgumentNullException("envelopeStatus is a required property for Signed and cannot be null");
            }
            this.EnvelopeStatus = envelopeStatus;
            this.SignedAt = signedAt;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "recipient_status", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string RecipientStatus { get; set; }

        [DataMember(Name = "envelope_status", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string EnvelopeStatus { get; set; }

        [DataMember(Name = "signed_at", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public DateTimeOffset SignedAt { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class Signed {\n");
            sb.Append("  RecipientStatus: ").Append(RecipientStatus).Append("\n");
            sb.Append("  EnvelopeStatus: ").Append(EnvelopeStatus).Append("\n");
            sb.Append("  SignedAt: ").Append(SignedAt).Append("\n");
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
