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
    [DataContract(Name = "SignSigningRequest_fields_inner")]
    public partial class SignSigningRequestFieldsInner
    {
        [JsonConstructorAttribute]
        protected SignSigningRequestFieldsInner()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public SignSigningRequestFieldsInner(string field = default, string text = default, bool? varChecked = default)
        {
            // to ensure "field" is required (not null)
            if (field == null)
            {
                throw new ArgumentNullException("field is a required property for SignSigningRequestFieldsInner and cannot be null");
            }
            this.Field = field;
            this.Text = text;
            this.Checked = varChecked;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "field", IsRequired = true, EmitDefaultValue = true)]
        public string Field { get; set; }

        [DataMember(Name = "text", EmitDefaultValue = false)]
        public string Text { get; set; }

        [DataMember(Name = "checked", EmitDefaultValue = false)]
        public bool? Checked { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SignSigningRequestFieldsInner {\n");
            sb.Append("  Field: ").Append(Field).Append("\n");
            sb.Append("  Text: ").Append(Text).Append("\n");
            sb.Append("  Checked: ").Append(Checked).Append("\n");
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
