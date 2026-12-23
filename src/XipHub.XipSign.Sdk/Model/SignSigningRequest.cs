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
    [DataContract(Name = "SignSigningRequest")]
    public partial class SignSigningRequest
    {
        public SignSigningRequest(List<SignSigningRequestFieldsInner> fields = default, string varTimeZone = default, string instruction = default, string reference = default)
        {
            this.Fields = fields;
            this.VarTimeZone = varTimeZone;
            this.Instruction = instruction;
            this.Reference = reference;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "fields", EmitDefaultValue = false)]
        public List<SignSigningRequestFieldsInner> Fields { get; set; }

        [DataMember(Name = "time_zone", EmitDefaultValue = false)]
        public string VarTimeZone { get; set; }

        [DataMember(Name = "instruction", EmitDefaultValue = false)]
        public string Instruction { get; set; }

        [DataMember(Name = "reference", EmitDefaultValue = false)]
        public string Reference { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SignSigningRequest {\n");
            sb.Append("  Fields: ").Append(Fields).Append("\n");
            sb.Append("  VarTimeZone: ").Append(VarTimeZone).Append("\n");
            sb.Append("  Instruction: ").Append(Instruction).Append("\n");
            sb.Append("  Reference: ").Append(Reference).Append("\n");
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
