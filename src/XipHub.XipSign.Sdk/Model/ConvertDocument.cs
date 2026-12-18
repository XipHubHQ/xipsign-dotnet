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
    [DataContract(Name = "ConvertDocument")]
    public partial class ConvertDocument
    {
        [JsonConstructorAttribute]
        protected ConvertDocument()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public ConvertDocument(string name = default, string contentBase64 = default)
        {
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException("name is a required property for ConvertDocument and cannot be null");
            }
            this.Name = name;
            // to ensure "contentBase64" is required (not null)
            if (contentBase64 == null)
            {
                throw new ArgumentNullException("contentBase64 is a required property for ConvertDocument and cannot be null");
            }
            this.ContentBase64 = contentBase64;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        public string Name { get; set; }

        [DataMember(Name = "content_base64", IsRequired = true, EmitDefaultValue = true)]
        public string ContentBase64 { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ConvertDocument {\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  ContentBase64: ").Append(ContentBase64).Append("\n");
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
