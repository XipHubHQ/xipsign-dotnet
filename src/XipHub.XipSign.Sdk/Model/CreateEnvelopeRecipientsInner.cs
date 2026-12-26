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
    [DataContract(Name = "CreateEnvelope_recipients_inner")]
    public partial class CreateEnvelopeRecipientsInner
    {
        [JsonConstructorAttribute]
        protected CreateEnvelopeRecipientsInner()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public CreateEnvelopeRecipientsInner(string name = default, string email = default, string role = @"signer", string hostEmail = default)
        {
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException("name is a required property for CreateEnvelopeRecipientsInner and cannot be null");
            }
            this.Name = name;
            // to ensure "email" is required (not null)
            if (email == null)
            {
                throw new ArgumentNullException("email is a required property for CreateEnvelopeRecipientsInner and cannot be null");
            }
            this.Email = email;
            // use default value if no "role" provided
            this.Role = role ?? @"signer";
            this.HostEmail = hostEmail;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        public string Name { get; set; }

        [DataMember(Name = "email", IsRequired = true, EmitDefaultValue = true)]
        public string Email { get; set; }

        [DataMember(Name = "role", EmitDefaultValue = false)]
        public string Role { get; set; }

        [DataMember(Name = "host_email", EmitDefaultValue = false)]
        public string HostEmail { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreateEnvelopeRecipientsInner {\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Email: ").Append(Email).Append("\n");
            sb.Append("  Role: ").Append(Role).Append("\n");
            sb.Append("  HostEmail: ").Append(HostEmail).Append("\n");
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
