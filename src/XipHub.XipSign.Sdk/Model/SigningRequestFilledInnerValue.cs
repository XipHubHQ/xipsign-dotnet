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
    [DataContract(Name = "SigningRequest_filled_inner_value")]
    public partial class SigningRequestFilledInnerValue
    {
        [JsonConstructorAttribute]
        protected SigningRequestFilledInnerValue()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public SigningRequestFilledInnerValue(string kind = default, string text = default, DateTime? day = default, bool? varChecked = default, string name = default, string markSha256 = default, SigningRequestFilledInnerValueSigner signer = default)
        {
            // to ensure "kind" is required (not null)
            if (kind == null)
            {
                throw new ArgumentNullException("kind is a required property for SigningRequestFilledInnerValue and cannot be null");
            }
            this.Kind = kind;
            this.Text = text;
            this.Day = day;
            this.Checked = varChecked;
            this.Name = name;
            this.MarkSha256 = markSha256;
            this.Signer = signer;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "kind", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Kind { get; set; }

        [DataMember(Name = "text", EmitDefaultValue = true)]
        public string Text { get; set; }

        [DataMember(Name = "day", EmitDefaultValue = true)]
        [JsonConverter(typeof(OpenAPIDateConverter))]
        public DateTime? Day { get; set; }

        [DataMember(Name = "checked", EmitDefaultValue = true)]
        public bool? Checked { get; set; }

        [DataMember(Name = "name", EmitDefaultValue = true)]
        public string Name { get; set; }

        [DataMember(Name = "mark_sha256", EmitDefaultValue = true)]
        public string MarkSha256 { get; set; }

        [DataMember(Name = "signer", EmitDefaultValue = true)]
        public SigningRequestFilledInnerValueSigner Signer { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SigningRequestFilledInnerValue {\n");
            sb.Append("  Kind: ").Append(Kind).Append("\n");
            sb.Append("  Text: ").Append(Text).Append("\n");
            sb.Append("  Day: ").Append(Day).Append("\n");
            sb.Append("  Checked: ").Append(Checked).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  MarkSha256: ").Append(MarkSha256).Append("\n");
            sb.Append("  Signer: ").Append(Signer).Append("\n");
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
