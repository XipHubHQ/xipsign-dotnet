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
    [DataContract(Name = "SigningRequest_fields_inner")]
    public partial class SigningRequestFieldsInner
    {
        [JsonConstructorAttribute]
        protected SigningRequestFieldsInner()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        public SigningRequestFieldsInner(string id = default, string kind = default, string documentId = default, long page = default, long x = default, long y = default, long width = default, long height = default, string text = default, bool? varChecked = default, SigningRequestFieldsInnerShownWhen shownWhen = default, string label = default, SigningRequestFieldsInnerAttached attached = default, long? maxBytes = default)
        {
            // to ensure "id" is required (not null)
            if (id == null)
            {
                throw new ArgumentNullException("id is a required property for SigningRequestFieldsInner and cannot be null");
            }
            this.Id = id;
            // to ensure "kind" is required (not null)
            if (kind == null)
            {
                throw new ArgumentNullException("kind is a required property for SigningRequestFieldsInner and cannot be null");
            }
            this.Kind = kind;
            // to ensure "documentId" is required (not null)
            if (documentId == null)
            {
                throw new ArgumentNullException("documentId is a required property for SigningRequestFieldsInner and cannot be null");
            }
            this.DocumentId = documentId;
            this.Page = page;
            this.X = x;
            this.Y = y;
            this.Width = width;
            this.Height = height;
            this.Text = text;
            // to ensure "varChecked" is required (not null)
            if (varChecked == null)
            {
                throw new ArgumentNullException("varChecked is a required property for SigningRequestFieldsInner and cannot be null");
            }
            this.Checked = varChecked;
            this.ShownWhen = shownWhen;
            this.Label = label;
            this.Attached = attached;
            this.MaxBytes = maxBytes;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Id { get; set; }

        [DataMember(Name = "kind", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string Kind { get; set; }

        [DataMember(Name = "document_id", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public string DocumentId { get; set; }

        [DataMember(Name = "page", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public long Page { get; set; }

        [DataMember(Name = "x", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public long X { get; set; }

        [DataMember(Name = "y", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public long Y { get; set; }

        [DataMember(Name = "width", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public long Width { get; set; }

        [DataMember(Name = "height", IsRequired = true, EmitDefaultValue = true)]
        [JsonProperty(Required = Required.Always)]
        public long Height { get; set; }

        [DataMember(Name = "text", IsRequired = true, EmitDefaultValue = true)]
        public string Text { get; set; }

        [DataMember(Name = "checked", IsRequired = true, EmitDefaultValue = true)]
        public bool? Checked { get; set; }

        [DataMember(Name = "shown_when", IsRequired = true, EmitDefaultValue = true)]
        public SigningRequestFieldsInnerShownWhen ShownWhen { get; set; }

        [DataMember(Name = "label", IsRequired = true, EmitDefaultValue = true)]
        public string Label { get; set; }

        [DataMember(Name = "attached", IsRequired = true, EmitDefaultValue = true)]
        public SigningRequestFieldsInnerAttached Attached { get; set; }

        [DataMember(Name = "max_bytes", IsRequired = true, EmitDefaultValue = true)]
        public long? MaxBytes { get; set; }

        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class SigningRequestFieldsInner {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  Kind: ").Append(Kind).Append("\n");
            sb.Append("  DocumentId: ").Append(DocumentId).Append("\n");
            sb.Append("  Page: ").Append(Page).Append("\n");
            sb.Append("  X: ").Append(X).Append("\n");
            sb.Append("  Y: ").Append(Y).Append("\n");
            sb.Append("  Width: ").Append(Width).Append("\n");
            sb.Append("  Height: ").Append(Height).Append("\n");
            sb.Append("  Text: ").Append(Text).Append("\n");
            sb.Append("  Checked: ").Append(Checked).Append("\n");
            sb.Append("  ShownWhen: ").Append(ShownWhen).Append("\n");
            sb.Append("  Label: ").Append(Label).Append("\n");
            sb.Append("  Attached: ").Append(Attached).Append("\n");
            sb.Append("  MaxBytes: ").Append(MaxBytes).Append("\n");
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
