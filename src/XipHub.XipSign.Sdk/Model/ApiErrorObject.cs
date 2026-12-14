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
    [DataContract(Name = "ApiErrorObject")]
    public partial class ApiErrorObject
    {
        [JsonConstructorAttribute]
        protected ApiErrorObject()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public ApiErrorObject(string code = default, string message = default, Object details = default, string requestId = default, List<string> validVersions = default)
        {
            // to ensure "code" is required (not null)
            if (code == null)
            {
                throw new ArgumentNullException("code is a required property for ApiErrorObject and cannot be null");
            }
            this.Code = code;
            // to ensure "message" is required (not null)
            if (message == null)
            {
                throw new ArgumentNullException("message is a required property for ApiErrorObject and cannot be null");
            }
            this.Message = message;
            // to ensure "requestId" is required (not null)
            if (requestId == null)
            {
                throw new ArgumentNullException("requestId is a required property for ApiErrorObject and cannot be null");
            }
            this.RequestId = requestId;
            this.Details = details;
            this.ValidVersions = validVersions;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "code", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Code { get; set; }

        [DataMember(Name = "message", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Message { get; set; }

        [DataMember(Name = "details", EmitDefaultValue = true)]
        public Object Details { get; set; }

        [DataMember(Name = "request_id", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string RequestId { get; set; }

        [DataMember(Name = "valid_versions", EmitDefaultValue = false)]
        [JsonProperty(Required = Required.DisallowNull, DefaultValueHandling = DefaultValueHandling.Ignore, ItemConverterType = typeof(XipHub.XipSign.Sdk.NoNullItems))]
        public List<string> ValidVersions { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ApiErrorObject {\n");
            sb.Append("  Code: ").Append(Code).Append("\n");
            sb.Append("  Message: ").Append(Message).Append("\n");
            sb.Append("  Details: ").Append(Details).Append("\n");
            sb.Append("  RequestId: ").Append(RequestId).Append("\n");
            sb.Append("  ValidVersions: ").Append(ValidVersions).Append("\n");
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
