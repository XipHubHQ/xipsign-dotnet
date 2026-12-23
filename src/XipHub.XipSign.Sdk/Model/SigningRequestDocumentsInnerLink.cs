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
    [DataContract(Name = "SigningRequest_documents_inner_link")]
    public partial class SigningRequestDocumentsInnerLink
    {
        [JsonConstructorAttribute]
        protected SigningRequestDocumentsInnerLink()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public SigningRequestDocumentsInnerLink(string url = default, DateTimeOffset expiresAt = default)
        {
            // to ensure "url" is required (not null)
            if (url == null)
            {
                throw new ArgumentNullException("url is a required property for SigningRequestDocumentsInnerLink and cannot be null");
            }
            this.Url = url;
            this.ExpiresAt = expiresAt;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "url", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Url { get; set; }

        [DataMember(Name = "expires_at", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public DateTimeOffset ExpiresAt { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        /// <summary>
        /// The model as text, with Url written as *. A log that takes the object apart, as
        /// Serilog's {@...} does, reads every property and writes Url whole.
        /// </summary>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SigningRequestDocumentsInnerLink {\n");
            sb.Append("  Url: ").Append(Url == null ? null : "*").Append("\n");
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
