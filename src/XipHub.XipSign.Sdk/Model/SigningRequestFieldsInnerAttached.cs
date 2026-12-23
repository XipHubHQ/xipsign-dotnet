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
    [DataContract(Name = "SigningRequest_fields_inner_attached")]
    public partial class SigningRequestFieldsInnerAttached
    {
        [JsonConstructorAttribute]
        protected SigningRequestFieldsInnerAttached()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public SigningRequestFieldsInnerAttached(string sha256 = default, string name = default, long pages = default)
        {
            // to ensure "sha256" is required (not null)
            if (sha256 == null)
            {
                throw new ArgumentNullException("sha256 is a required property for SigningRequestFieldsInnerAttached and cannot be null");
            }
            this.Sha256 = sha256;
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException("name is a required property for SigningRequestFieldsInnerAttached and cannot be null");
            }
            this.Name = name;
            this.Pages = pages;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "sha256", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Sha256 { get; set; }

        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Name { get; set; }

        [DataMember(Name = "pages", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public long Pages { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SigningRequestFieldsInnerAttached {\n");
            sb.Append("  Sha256: ").Append(Sha256).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Pages: ").Append(Pages).Append("\n");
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
