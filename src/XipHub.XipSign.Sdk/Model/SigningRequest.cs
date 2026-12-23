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
    [DataContract(Name = "SigningRequest")]
    public partial class SigningRequest
    {
        [JsonConstructorAttribute]
        protected SigningRequest()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public SigningRequest(SigningRequestEnvelope envelope = default, SigningRequestSender sender = default, SigningRequestRecipient recipient = default, List<SigningRequestFieldsInner> fields = default, List<SigningRequestDocumentsInner> documents = default, List<SigningRequestFilledInner> filled = default)
        {
            // to ensure "envelope" is required (not null)
            if (envelope == null)
            {
                throw new ArgumentNullException("envelope is a required property for SigningRequest and cannot be null");
            }
            this.Envelope = envelope;
            // to ensure "sender" is required (not null)
            if (sender == null)
            {
                throw new ArgumentNullException("sender is a required property for SigningRequest and cannot be null");
            }
            this.Sender = sender;
            // to ensure "recipient" is required (not null)
            if (recipient == null)
            {
                throw new ArgumentNullException("recipient is a required property for SigningRequest and cannot be null");
            }
            this.Recipient = recipient;
            // to ensure "fields" is required (not null)
            if (fields == null)
            {
                throw new ArgumentNullException("fields is a required property for SigningRequest and cannot be null");
            }
            this.Fields = fields;
            // to ensure "documents" is required (not null)
            if (documents == null)
            {
                throw new ArgumentNullException("documents is a required property for SigningRequest and cannot be null");
            }
            this.Documents = documents;
            // to ensure "filled" is required (not null)
            if (filled == null)
            {
                throw new ArgumentNullException("filled is a required property for SigningRequest and cannot be null");
            }
            this.Filled = filled;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "envelope", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public SigningRequestEnvelope Envelope { get; set; }

        [DataMember(Name = "sender", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public SigningRequestSender Sender { get; set; }

        [DataMember(Name = "recipient", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public SigningRequestRecipient Recipient { get; set; }

        [DataMember(Name = "fields", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always, ItemConverterType = typeof(XipHub.XipSign.Sdk.NoNullItems))]
        public List<SigningRequestFieldsInner> Fields { get; set; }

        [DataMember(Name = "documents", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always, ItemConverterType = typeof(XipHub.XipSign.Sdk.NoNullItems))]
        public List<SigningRequestDocumentsInner> Documents { get; set; }

        [DataMember(Name = "filled", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always, ItemConverterType = typeof(XipHub.XipSign.Sdk.NoNullItems))]
        public List<SigningRequestFilledInner> Filled { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SigningRequest {\n");
            sb.Append("  Envelope: ").Append(Envelope).Append("\n");
            sb.Append("  Sender: ").Append(Sender).Append("\n");
            sb.Append("  Recipient: ").Append(Recipient).Append("\n");
            sb.Append("  Fields: ").Append(Fields).Append("\n");
            sb.Append("  Documents: ").Append(Documents).Append("\n");
            sb.Append("  Filled: ").Append(Filled).Append("\n");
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
