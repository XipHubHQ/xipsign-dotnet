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
    [DataContract(Name = "CreateEnvelope_fields_inner_shown_when")]
    public partial class CreateEnvelopeFieldsInnerShownWhen
    {
        [JsonConstructorAttribute]
        protected CreateEnvelopeFieldsInnerShownWhen()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public CreateEnvelopeFieldsInnerShownWhen(long field = default, bool varChecked = default)
        {
            this.Field = field;
            this.Checked = varChecked;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "field", IsRequired = true, EmitDefaultValue = true)]
        public long Field { get; set; }

        [DataMember(Name = "checked", IsRequired = true, EmitDefaultValue = true)]
        public bool Checked { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreateEnvelopeFieldsInnerShownWhen {\n");
            sb.Append("  Field: ").Append(Field).Append("\n");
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
