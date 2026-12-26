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
    [DataContract(Name = "SealedCopyDownload")]
    public partial class SealedCopyDownload
    {
        [JsonConstructorAttribute]
        protected SealedCopyDownload()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public SealedCopyDownload(long sizeBytes = default, string sha256 = default, DateTimeOffset sealedAt = default, string url = default, DateTimeOffset expiresAt = default)
        {
            this.SizeBytes = sizeBytes;
            // to ensure "sha256" is required (not null)
            if (sha256 == null)
            {
                throw new ArgumentNullException("sha256 is a required property for SealedCopyDownload and cannot be null");
            }
            this.Sha256 = sha256;
            this.SealedAt = sealedAt;
            // to ensure "url" is required (not null)
            if (url == null)
            {
                throw new ArgumentNullException("url is a required property for SealedCopyDownload and cannot be null");
            }
            this.Url = url;
            this.ExpiresAt = expiresAt;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "size_bytes", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public long SizeBytes { get; set; }

        [DataMember(Name = "sha256", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Sha256 { get; set; }

        [DataMember(Name = "sealed_at", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public DateTimeOffset SealedAt { get; set; }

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
            sb.Append("class SealedCopyDownload {\n");
            sb.Append("  SizeBytes: ").Append(SizeBytes).Append("\n");
            sb.Append("  Sha256: ").Append(Sha256).Append("\n");
            sb.Append("  SealedAt: ").Append(SealedAt).Append("\n");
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
