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
    [DataContract(Name = "SigningRequest_recipient")]
    public partial class SigningRequestRecipient
    {
        [JsonConstructorAttribute]
        protected SigningRequestRecipient()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public SigningRequestRecipient(string id = default, long order = default, string name = default, string email = default, string role = default, string status = default)
        {
            // to ensure "id" is required (not null)
            if (id == null)
            {
                throw new ArgumentNullException("id is a required property for SigningRequestRecipient and cannot be null");
            }
            this.Id = id;
            this.Order = order;
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException("name is a required property for SigningRequestRecipient and cannot be null");
            }
            this.Name = name;
            // to ensure "email" is required (not null)
            if (email == null)
            {
                throw new ArgumentNullException("email is a required property for SigningRequestRecipient and cannot be null");
            }
            this.Email = email;
            // to ensure "role" is required (not null)
            if (role == null)
            {
                throw new ArgumentNullException("role is a required property for SigningRequestRecipient and cannot be null");
            }
            this.Role = role;
            // to ensure "status" is required (not null)
            if (status == null)
            {
                throw new ArgumentNullException("status is a required property for SigningRequestRecipient and cannot be null");
            }
            this.Status = status;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Id { get; set; }

        [DataMember(Name = "order", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public long Order { get; set; }

        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Name { get; set; }

        [DataMember(Name = "email", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Email { get; set; }

        [DataMember(Name = "role", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Role { get; set; }

        [DataMember(Name = "status", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Status { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SigningRequestRecipient {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Order: ").Append(Order).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Email: ").Append(Email).Append("\n");
            sb.Append("  Role: ").Append(Role).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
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
