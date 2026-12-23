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
    [DataContract(Name = "CreateEnvelope_fields_inner")]
    public partial class CreateEnvelopeFieldsInner
    {
        [JsonConstructorAttribute]
        protected CreateEnvelopeFieldsInner()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public CreateEnvelopeFieldsInner(string kind = default, long recipient = default, long document = default, long page = default, long x = default, long y = default, long width = default, long height = default, CreateEnvelopeFieldsInnerShownWhen shownWhen = default, Object value = default, string label = default)
        {
            // to ensure "kind" is required (not null)
            if (kind == null)
            {
                throw new ArgumentNullException("kind is a required property for CreateEnvelopeFieldsInner and cannot be null");
            }
            this.Kind = kind;
            this.Recipient = recipient;
            this.Document = document;
            this.Page = page;
            this.X = x;
            this.Y = y;
            this.Width = width;
            this.Height = height;
            this.ShownWhen = shownWhen;
            this.Value = value;
            this.Label = label;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "kind", IsRequired = true, EmitDefaultValue = true)]
        public string Kind { get; set; }

        [DataMember(Name = "recipient", IsRequired = true, EmitDefaultValue = true)]
        public long Recipient { get; set; }

        [DataMember(Name = "document", IsRequired = true, EmitDefaultValue = true)]
        public long Document { get; set; }

        [DataMember(Name = "page", IsRequired = true, EmitDefaultValue = true)]
        public long Page { get; set; }

        [DataMember(Name = "x", IsRequired = true, EmitDefaultValue = true)]
        public long X { get; set; }

        [DataMember(Name = "y", IsRequired = true, EmitDefaultValue = true)]
        public long Y { get; set; }

        [DataMember(Name = "width", IsRequired = true, EmitDefaultValue = true)]
        public long Width { get; set; }

        [DataMember(Name = "height", IsRequired = true, EmitDefaultValue = true)]
        public long Height { get; set; }

        [DataMember(Name = "shown_when", EmitDefaultValue = false)]
        public CreateEnvelopeFieldsInnerShownWhen ShownWhen { get; set; }

        [DataMember(Name = "value", EmitDefaultValue = false)]
        public Object Value { get; set; }

        [DataMember(Name = "label", EmitDefaultValue = false)]
        public string Label { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CreateEnvelopeFieldsInner {\n");
            sb.Append("  Kind: ").Append(Kind).Append("\n");
            sb.Append("  Recipient: ").Append(Recipient).Append("\n");
            sb.Append("  Document: ").Append(Document).Append("\n");
            sb.Append("  Page: ").Append(Page).Append("\n");
            sb.Append("  X: ").Append(X).Append("\n");
            sb.Append("  Y: ").Append(Y).Append("\n");
            sb.Append("  Width: ").Append(Width).Append("\n");
            sb.Append("  Height: ").Append(Height).Append("\n");
            sb.Append("  ShownWhen: ").Append(ShownWhen).Append("\n");
            sb.Append("  Value: ").Append(Value).Append("\n");
            sb.Append("  Label: ").Append(Label).Append("\n");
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
