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
    [DataContract(Name = "CreateDraft")]
    public partial class CreateDraft
    {
        [JsonConstructorAttribute]
        protected CreateDraft()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public CreateDraft(string senderEmail = default, List<CreateDraftDocumentsInner> documents = default)
        {
            // to ensure "senderEmail" is required (not null)
            if (senderEmail == null)
            {
                throw new ArgumentNullException("senderEmail is a required property for CreateDraft and cannot be null");
            }
            this.SenderEmail = senderEmail;
            // to ensure "documents" is required (not null)
            if (documents == null)
            {
                throw new ArgumentNullException("documents is a required property for CreateDraft and cannot be null");
            }
            this.Documents = documents;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "sender_email", IsRequired = true, EmitDefaultValue = true)]
        public string SenderEmail { get; set; }

        [DataMember(Name = "documents", IsRequired = true, EmitDefaultValue = true)]
        public List<CreateDraftDocumentsInner> Documents { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreateDraft {\n");
            sb.Append("  SenderEmail: ").Append(SenderEmail).Append("\n");
            sb.Append("  Documents: ").Append(Documents).Append("\n");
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
