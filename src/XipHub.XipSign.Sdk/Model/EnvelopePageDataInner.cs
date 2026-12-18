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
    [DataContract(Name = "EnvelopePage_data_inner")]
    public partial class EnvelopePageDataInner
    {
        [JsonConstructorAttribute]
        protected EnvelopePageDataInner()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public EnvelopePageDataInner(string id = default, string title = default, string status = default, List<string> recipients = default, List<string> waitingOn = default, string declinedBy = default, DateTimeOffset updatedAt = default, string state = default)
        {
            // to ensure "id" is required (not null)
            if (id == null)
            {
                throw new ArgumentNullException("id is a required property for EnvelopePageDataInner and cannot be null");
            }
            this.Id = id;
            // to ensure "title" is required (not null)
            if (title == null)
            {
                throw new ArgumentNullException("title is a required property for EnvelopePageDataInner and cannot be null");
            }
            this.Title = title;
            // to ensure "status" is required (not null)
            if (status == null)
            {
                throw new ArgumentNullException("status is a required property for EnvelopePageDataInner and cannot be null");
            }
            this.Status = status;
            // to ensure "recipients" is required (not null)
            if (recipients == null)
            {
                throw new ArgumentNullException("recipients is a required property for EnvelopePageDataInner and cannot be null");
            }
            this.Recipients = recipients;
            // to ensure "waitingOn" is required (not null)
            if (waitingOn == null)
            {
                throw new ArgumentNullException("waitingOn is a required property for EnvelopePageDataInner and cannot be null");
            }
            this.WaitingOn = waitingOn;
            this.DeclinedBy = declinedBy;
            this.UpdatedAt = updatedAt;
            // to ensure "state" is required (not null)
            if (state == null)
            {
                throw new ArgumentNullException("state is a required property for EnvelopePageDataInner and cannot be null");
            }
            this.State = state;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Id { get; set; }

        [DataMember(Name = "title", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Title { get; set; }

        [DataMember(Name = "status", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Status { get; set; }

        [DataMember(Name = "recipients", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always, ItemConverterType = typeof(XipHub.XipSign.Sdk.NoNullItems))]
        public List<string> Recipients { get; set; }

        [DataMember(Name = "waiting_on", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always, ItemConverterType = typeof(XipHub.XipSign.Sdk.NoNullItems))]
        public List<string> WaitingOn { get; set; }

        [DataMember(Name = "declined_by", IsRequired = true, EmitDefaultValue = true)]
        public string DeclinedBy { get; set; }

        [DataMember(Name = "updated_at", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public DateTimeOffset UpdatedAt { get; set; }

        [DataMember(Name = "state", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string State { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class EnvelopePageDataInner {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  Recipients: ").Append(Recipients).Append("\n");
            sb.Append("  WaitingOn: ").Append(WaitingOn).Append("\n");
            sb.Append("  DeclinedBy: ").Append(DeclinedBy).Append("\n");
            sb.Append("  UpdatedAt: ").Append(UpdatedAt).Append("\n");
            sb.Append("  State: ").Append(State).Append("\n");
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
