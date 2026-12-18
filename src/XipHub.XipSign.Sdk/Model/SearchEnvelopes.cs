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
    [DataContract(Name = "SearchEnvelopes")]
    public partial class SearchEnvelopes
    {
        [JsonConstructorAttribute]
        protected SearchEnvelopes()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public SearchEnvelopes(string q = default, string state = default, string startingAfter = default, string endingBefore = default, int limit = 20)
        {
            // to ensure "q" is required (not null)
            if (q == null)
            {
                throw new ArgumentNullException("q is a required property for SearchEnvelopes and cannot be null");
            }
            this.Q = q;
            this.State = state;
            this.StartingAfter = startingAfter;
            this.EndingBefore = endingBefore;
            this.Limit = limit;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "q", IsRequired = true, EmitDefaultValue = true)]
        public string Q { get; set; }

        [DataMember(Name = "state", EmitDefaultValue = false)]
        public string State { get; set; }

        [DataMember(Name = "starting_after", EmitDefaultValue = false)]
        public string StartingAfter { get; set; }

        [DataMember(Name = "ending_before", EmitDefaultValue = false)]
        public string EndingBefore { get; set; }

        [DataMember(Name = "limit", EmitDefaultValue = false)]
        public int Limit { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SearchEnvelopes {\n");
            sb.Append("  Q: ").Append(Q).Append("\n");
            sb.Append("  State: ").Append(State).Append("\n");
            sb.Append("  StartingAfter: ").Append(StartingAfter).Append("\n");
            sb.Append("  EndingBefore: ").Append(EndingBefore).Append("\n");
            sb.Append("  Limit: ").Append(Limit).Append("\n");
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
