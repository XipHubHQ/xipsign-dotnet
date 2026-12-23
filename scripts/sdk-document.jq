# Writes the document openapi-generator generates the SDK from, out of openapi.json, the API's
# document. Each step sets aside what the SDK doesn't offer or XipSignClient sends on every request,
# or what the generated code would read more narrowly than the API answers, and refuses a document
# whose shape the step doesn't know, so that a change there is looked at before the SDK is
# generated. openapi.json itself is what the specs read the SDK's requests against. Run with the
# scripts folder as jq's library: jq -L scripts -f scripts/sdk-document.jq openapi.json
include "schemas";

def operations(f): .paths |= map_values(map_values(if type == "object" then f else . end));

# The SDK takes one credential, which XipSignClient sends on every request as a bearer token: an
# org's API key, which most operations take, or the access token of an app a person connected to
# their organization, which the rest take. The document's security is set aside, so that no call
# takes a credential of its own; any other scheme is refused.
[{"bearerAuth": []}] as $key
| [{"appToken": []}] as $token
| if (.components.securitySchemes | keys) != ["appToken", "bearerAuth"]
    or ([.components.securitySchemes[] | {type, scheme}] | unique) != [{"type": "http", "scheme": "bearer"}]
    or .security != $key
    or [.paths[][] | objects | select(has("security") and .security != $key and .security != $token)] != []
  then error("openapi.json's security isn't an API key or an app's access token, each as a bearer token: see what the SDK should offer before generating it")
  else . end
| del(.components.securitySchemes, .security)
| operations(del(.security))

# XipSignClient names ApiVersion.Value in Xip-Version on every request, so no call takes a version of
# its own.
| .info.version as $version
| if (.components.parameters.XipVersion | .name != "Xip-Version" or .in != "header" or (.required // false) or .schema.enum != [$version]) then
    error("openapi.json's Xip-Version isn't an optional header taking \($version) alone: see how the SDK should offer a choice of versions before generating it")
  else . end
| operations(if has("parameters") then .parameters |= map(select(. != {"$ref": "#/components/parameters/XipVersion"})) else . end)
| del(.components.parameters.XipVersion)
| if [.. | objects | select(.name? == "Xip-Version" or ."$ref"? == "#/components/parameters/XipVersion")] != [] then
    error("openapi.json names Xip-Version somewhere other than its parameter XipVersion: see how the SDK should send it before generating it")
  else . end

# Every call sits in one class, XipSignApi, which XipSignClient extends.
| del(.tags)
| operations(.tags = ["XipSign"])

# A path's parameters are each an id, which scripts/generate.sh has every call refuse where it would
# make the path another route's: the step refuses a document with a path parameter of another name,
# or with another parameter of that name, so that how it is sent is looked at first.
| if [.paths | to_entries[] | .key as $path | .value[] | objects | .parameters[]? | select(.in? == "path")
      | select(.name != "id" or .required != true or .schema.type != "string" or ($path | contains("{id}") | not))] != []
    or [.paths[][] | objects | .parameters[]? | select(.in? != "path" and .name? == "id")] != []
    or [.paths | keys[] | select(test("[{]") and (test("^/[a-z-]+/[{]id[}](/[a-z-]+)?$") | not))] != []
  then error("openapi.json's paths take a parameter other than one id, a string, as a segment of its own: see how the SDK should send it before generating it")
  else . end

# The webhooks are XipSign's requests to your server, which the generator would make into methods
# that post an event to the API. Each carries an event, which the SDK reads as one WebhookEvent,
# what VerifyWebhook answers. An event of an envelope is WebhookEvent as it is. An event of a
# recipient's turn differs in its type, which is a string in every event read, and in its data,
# which is the envelope with recipient_id, the recipient whose turn it tells of. The envelope is read
# as Envelope, which names no member beyond its own, so the event itself holds recipient_id, which
# Webhooks.VerifyAt reads from the data. Every event's data is the envelope as Envelope has it,
# member for member, so the event names Envelope there: an event's envelope and a call's are one
# type. The step refuses a webhook whose body is neither of the two.
| "#/components/schemas/WebhookEvent" as $event
| . as $document
| ($event | named($document)) as $envelopeEvent
| .components.schemas.Envelope as $envelope
| if $envelopeEvent.properties.data != $envelope then
    error("WebhookEvent's data isn't the Envelope schema, member for member: see how the SDK should type an event before generating it")
  else . end
| if [[.webhooks[][] | .requestBody.content["application/json"].schema."$ref"] | unique | .[]
      | select(. != $event) | named($document)
      | .properties.data.properties.recipient_id as $recipient
      | select(del(.properties.type, .properties.data) != ($envelopeEvent | del(.properties.type, .properties.data))
          or $recipient.type != "string"
          or .properties.data != ($envelope | .properties.recipient_id = $recipient | .required += ["recipient_id"]))]
      != []
  then error("openapi.json's webhooks don't each carry WebhookEvent, or that event with a recipient_id in its envelope: see which bodies the SDK should type before generating it")
  else . end
| del(.webhooks)
| .components.schemas.WebhookEvent.properties.data = {"$ref": "#/components/schemas/Envelope"}
| .components.schemas.WebhookEvent.properties.recipient_id = {
    type: "string",
    description: "The recipient whose turn the event tells of: recipient.signed, recipient.approved and recipient.handed_off each carry one, in their data. The event's data holds it too, among its AdditionalProperties."
  }

# Every answer is JSON or, where a call goes through with nothing to answer, a 204 and no success
# with a body beside it, and none is a redirect: the generated code reads nothing else as an answer.
| if [.paths[][] | objects | .responses[] | select(has("content")) | .content | keys[] | select(. != "application/json")] != []
    or [.paths[][] | objects | .responses | keys[] | select(startswith("3"))] != []
    or [.paths[][] | objects | .responses | to_entries[] | select((.key | startswith("2")) and (.value | has("content") | not) and .key != "204")] != []
    or [.paths[][] | objects | .responses | select(has("204") and any(to_entries[]; (.key | startswith("2")) and (.value | has("content"))))] != []
  then error("openapi.json answers a media type other than JSON, a success with no body that is no 204, a 204 beside a success with a body, or a redirect: see how the SDK should read it before generating it")
  else . end

# A date-time a call takes in its query would be written by .NET in a form of its own, with seven
# decimals: none is taken, and the step refuses one, so that how it is written is looked at first.
| if [.paths[][] | objects | .parameters[]? | select(.in? == "query" and .schema.format? == "date-time")] != [] then
    error("an operation of openapi.json takes a date-time in its query: see how the SDK should write it before generating it")
  else . end

# What no call of the SDK and no webhook body leads to goes, so that no type is written for it and
# the steps below read only what the SDK holds.
| . as $document
| (((.paths | refs) + [$event]) | reachable($document)) as $used
| .components |= with_entries(
    .key as $section
    | .value |= with_entries(select("#/components/\($section)/\(.key)" as $ref | $used | index($ref) != null)))

# A request body is JSON by a reference to one of the schemas, and no schema is both sent and
# answered, so that each step below knows a schema as the one or the other.
| . as $document
| [.paths[][] | objects | select(has("requestBody")) | .requestBody] as $bodies
| if [$bodies[] | select((.content | keys) != ["application/json"] or (.content["application/json"].schema | keys) != ["$ref"])] != [] then
    error("a request body in openapi.json isn't JSON by a reference to one of its schemas: see how the SDK should write it before generating it")
  else . end
| [[$bodies[].content["application/json"].schema."$ref"] | reachable($document)[]] as $sent
| [((([.paths[][] | objects | .responses[]] | refs) + [$event]) | reachable($document))[]] as $answered
| if [$sent[] | select(. as $ref | $answered | index($ref) != null)] != [] then
    error("a schema of openapi.json is both sent and answered: see how the SDK should read and write it before generating it")
  else . end

# A request's member that may be null would be written by the generator as one that isn't sent as
# null: no request member may be null, and the step refuses one, so that how it is sent is looked at.
| if [$sent[] | named($document) | .. | objects
      | select(((.anyOf? // []) | any(.type? == "null")) or ((.type? | type) == "array"))] != []
  then error("a request member of openapi.json may be null: see how the SDK should send null before generating it")
  else . end

# A field an envelope is sent with is one of seven kinds, each of the same members but for the value
# a text field and a checkbox take, a text and a tick, and the label an attachment takes. The
# generator would write the choice as seven types tried in turn on reading, which the kinds of one
# shape all match: the seven become one shape, its kind the string it is, its value any JSON value
# and its label a string, which the API checks against the kind.
| ["document", "height", "kind", "page", "recipient", "width", "x", "y"] as $members
| .components.schemas.CreateEnvelope.properties.fields.items as $items
| [$items.oneOf[]?] as $kinds
| [$kinds[].properties.label | select(. != null)] as $labels
| if ($items | keys) != ["oneOf"]
    or [$kinds[] | select(.type != "object" or .additionalProperties != false or (.required | sort) != $members
        or .properties.kind != {"type": "string", "const": .properties.kind.const} or (.properties.kind.const | type) != "string")] != []
    or ([$kinds[].properties.kind.const] | unique | length) != ($kinds | length)
    or ([$kinds[] | .properties | del(.kind, .value, .label)] | unique | length) != 1
    or ($labels | unique | length) != 1
    or ([$kinds[] | .properties | keys - $members] | add | unique) != ["label", "shown_when", "value"]
  then error("openapi.json's fields aren't kinds of one shape, a value and a label: see how the SDK should write them before generating it")
  else . end
| .components.schemas.CreateEnvelope.properties.fields.items = {
    type: "object",
    properties: (($kinds[0].properties | .kind = {type: "string"}) + {value: {}, label: $labels[0]}),
    required: $kinds[0].required,
    additionalProperties: false
  }

# What a signer fills in as they sign is a text or a tick, each naming its field. The generator
# would write the choice as two types tried in turn: the two become one shape, a field with its
# text or its tick, which the API checks against the field. Each is one that may be absent, so that
# C# holds a tick that isn't given as none and sends only what is given (scripts/generate.sh).
| .components.schemas.SignSigningRequest.properties.fields.items as $filled
| [$filled.anyOf[]?] as $shapes
| if ($filled | keys) != ["anyOf"]
    or [$shapes[] | select(.type != "object" or .additionalProperties != false or (.properties | has("field") | not)
        or (.required | sort) != (.properties | keys) or (.properties | length) != 2)] != []
    or ([$shapes[].properties.field] | unique | length) != 1
    or ([$shapes[].properties | keys - ["field"]] | unique | length) != ($shapes | length)
  then error("openapi.json's filled fields aren't a field and one value each: see how the SDK should write them before generating it")
  else . end
| .components.schemas.SignSigningRequest.properties.fields.items = {
    type: "object",
    properties: ([$shapes[].properties] | add | with_entries(if .key == "field" then . else .value = {anyOf: [.value, {type: "null"}]} end)),
    required: ["field"],
    additionalProperties: false
  }

# What a signing request shows as already filled in is one of five kinds, each with members of its
# own. The generator would write the choice as five types tried in turn: the five become one shape
# of every member, its kind a string and each other member one that may be absent, so that C# holds it
# as one that may be null. The mark x-xipsign-kinds holds each kind's members, every one of them
# needed, which scripts/generate.sh writes into FilledKinds.cs, by which FilledValues.cs reads the
# object: a known kind is held to its own, and a kind the document doesn't name, as one
# added later, is handed on as it came, since its members may bear the names of a known kind's with
# another type.
| .components.schemas.SigningRequest.properties.filled.items.properties.value as $value
| [$value.oneOf[]?] as $shapes
| if ($value | keys) != ["oneOf"]
    or [$shapes[] | select(.type != "object" or .additionalProperties != false or (.required | sort) != (.properties | keys)
        or .properties.kind != {"type": "string", "const": .properties.kind.const} or (.properties.kind.const | type) != "string")] != []
    or ([$shapes[].properties.kind.const] | unique | length) != ($shapes | length)
    or ([$shapes[].properties[] | select((.type | type) != "string" or .type == "null" or has("anyOf") or has("oneOf"))] != [])
    or ([$shapes[].properties | del(.kind) | to_entries[]] | group_by(.key) | any(map(.value) | unique | length > 1))
    or ([$shapes[] | .properties.kind.const, (.properties | keys[]) | select(test("^[a-z][a-z0-9_]*$") | not)] != [])
  then error("openapi.json's filled values aren't kinds, each with members of its own, none that may be null, named in a to z, 0 to 9 and _: see how the SDK should read them before generating it")
  else . end
| .components.schemas.SigningRequest.properties.filled.items.properties.value = {
    type: "object",
    properties: (([$shapes[].properties] | add) | with_entries(.value = {anyOf: [.value, {type: "null"}]}) | .kind = {type: "string"}),
    required: ["kind"],
    additionalProperties: false,
    "x-xipsign-kinds": [$shapes[] | {kind: .properties.kind.const, members: (.required - ["kind"])}]
  }

# What is left of a oneOf or an anyOf says a member may be null.
| if [.components.schemas | .. | objects | select(has("allOf") or has("oneOf"))] != []
    or [.components.schemas | .. | objects | select(has("anyOf")) | select((.anyOf | length) != 2 or .anyOf[1] != {"type": "null"})] != []
  then error("openapi.json's schemas hold a choice of shapes this filter doesn't know: see how the SDK should read it before generating it")
  else . end

# An address an answer holds is its own credential, which reads or opens what it names with no key:
# SealedCopyDownload's url reads the sealed copy, SigningSession's embed_url opens the signing page
# as its signer, DraftCreated's prepare_url opens the draft and the link of a signing request's
# document reads that document. A new webhook's secret, which createWebhook answers once, is a
# credential too. scripts/generate.sh has each type that holds one print it as *, so the step
# refuses a document whose answers hold an address anywhere else.
| [.components.schemas | to_entries[]
    | select("#/components/schemas/\(.key)" as $ref | $answered | index($ref) != null)
    | .key as $name
    | .value | paths(objects | .format? == "uri") | "\($name).\(map(tostring) | join("."))"]
  as $addresses
| if ($addresses | sort) != ["DraftCreated.properties.prepare_url.anyOf.0", "SealedCopyDownload.properties.url", "SigningRequest.properties.documents.items.properties.link.properties.url", "SigningSession.properties.embed_url.anyOf.0"] then
    error("openapi.json's answers hold an address other than the sealed copy's, a signing request's document's, the signing session's and the draft's: see which are credentials before generating it")
  else . end
| .components.schemas.WebhookCreated.properties.secret as $secret
| if ($secret.anyOf | length) != 2 or $secret.anyOf[0].type != "string" or $secret.anyOf[1] != {"type": "null"} then
    error("WebhookCreated's secret isn't a string or null: see how it is kept from being printed before generating it")
  else . end

# Which values a member takes is the API's to check, and an answer may gain a value of a set within
# its version, which the SDK reads rather than refuses: each enum and const under the schemas is set
# aside, so that a value is sent and read as the string it is. Each answered schema is opened, since
# the generated code would refuse a member a closed one doesn't name, as the document's Additions
# rule allows an answer to gain.
| if [.components.schemas | .. | objects | select((.enum? | type) == "array" or has("const")) | select(.type != "string")] != [] then
    error("an enum or a const under openapi.json's schemas isn't on a string: see how the SDK should read it before generating it")
  else . end
| .components.schemas |= walk(if type == "object" and .type? == "string" then del(.enum, .const) else . end)
| .components.schemas |= with_entries(
    if "#/components/schemas/\(.key)" as $ref | $answered | index($ref) != null then
      .value |= walk(if type == "object" and .additionalProperties? == false then del(.additionalProperties) else . end)
    else . end)

# The generator drops the description of a nullable member and keeps that of the schema inside it,
# so the description moves in. A nullable member is one the document writes as anyOf a schema and
# null.
| .components.schemas |= walk(
    if type == "object" and has("description") and (.anyOf? | type == "array")
    then .description as $text | .anyOf[0] += {description: $text} | del(.description)
    else . end)

# A model that types the members it takes beyond its own would carry them in a dictionary of that
# type in C#: an unknown member is read into the model's AdditionalProperties instead, as in every
# model.
| .components.schemas |= walk(
    if type == "object" and has("properties") and (.additionalProperties? | type) == "object" then del(.additionalProperties) else . end)

# An integer the document lets pass 32 bits, such as a document's size in bytes, is an int64: the
# generator would make it an int32, which a size past 2 GiB doesn't fit.
| walk(
    if type == "object"
       and (.type? == "integer" or ((.type? | type) == "array" and (.type | index("integer")) != null))
       and (.maximum // 9007199254740991) > 2147483647 and (has("format") | not)
    then .format = "int64"
    else . end)
