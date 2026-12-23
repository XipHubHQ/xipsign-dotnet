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
    [DataContract(Name = "SigningRequestPage")]
    public partial class SigningRequestPage
    {
        [JsonConstructorAttribute]
        protected SigningRequestPage()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public SigningRequestPage(List<SigningRequestPageDataInner> data = default, bool hasMore = default, string nextCursor = default, string previousCursor = default)
        {
            // to ensure "data" is required (not null)
            if (data == null)
            {
                throw new ArgumentNullException("data is a required property for SigningRequestPage and cannot be null");
            }
            this.Data = data;
            this.HasMore = hasMore;
            this.NextCursor = nextCursor;
            this.PreviousCursor = previousCursor;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "data", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always, ItemConverterType = typeof(XipHub.XipSign.Sdk.NoNullItems))]
        public List<SigningRequestPageDataInner> Data { get; set; }

        [DataMember(Name = "has_more", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public bool HasMore { get; set; }

        [DataMember(Name = "next_cursor", IsRequired = true, EmitDefaultValue = true)]
        public string NextCursor { get; set; }

        [DataMember(Name = "previous_cursor", IsRequired = true, EmitDefaultValue = true)]
        public string PreviousCursor { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SigningRequestPage {\n");
            sb.Append("  Data: ").Append(Data).Append("\n");
            sb.Append("  HasMore: ").Append(HasMore).Append("\n");
            sb.Append("  NextCursor: ").Append(NextCursor).Append("\n");
            sb.Append("  PreviousCursor: ").Append(PreviousCursor).Append("\n");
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
