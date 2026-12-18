# Lists, out of the document scripts/sdk-document.jq writes, what scripts/generate.sh reads an
# answer's members by: each object schema an answer or a webhook's body holds, by the name
# openapi-generator gives it, as "answered<TAB><name>"; each member such a schema requires and lets
# be null, as "null<TAB><name><TAB><member>"; each member it may leave out and doesn't let be null,
# as "optional<TAB><name><TAB><member>"; and each list it holds whose items aren't let be null, as
# "items<TAB><name><TAB><member>". The generator names a schema of the components by its key, an
# object a member holds by its owner's name and the member's, and an object an array member holds by
# those and "inner", unless openapi-generator.yaml's inlineSchemaNameMappings, given as $renamed,
# names it otherwise. Run with the scripts folder as jq's library:
#
#     jq -r -L scripts --argjson renamed <mappings> -f scripts/answers.jq <document>
include "schemas";

# The schema a member holds, past the null it may be.
def held: if (.anyOf? | type) == "array" then .anyOf[0] else . end;

# Whether a schema is an array's, as its type or among its types.
def is_array: .type? == "array" or ((.type? | type) == "array" and (.type | index("array")) != null);

# Whether a schema takes null: one that lets a value be null, or one that names no type, which takes
# any value.
def takes_null:
  nullable
  or ((has("type") or has("$ref") or has("anyOf") or has("oneOf") or has("allOf") or has("enum") or has("const")) | not);

# Each object schema this one is or holds, with the name the generator gives it.
def shapes($given):
  ($renamed[$given] // $given) as $name
  | select((.properties? | type) == "object")
  | {name: $name, schema: .},
    (.properties | to_entries[] | .key as $member | .value | held
      | if is_array then .items | select(has("$ref") | not) | shapes("\($name)_\($member)_inner")
        else select(has("$ref") | not) | shapes("\($name)_\($member)") end);

. as $document
| ((([.paths[][] | objects | .responses[]] | refs) + ["#/components/schemas/WebhookEvent"]) | reachable($document))
| [.[] | select(startswith("#/components/schemas/")) | ltrimstr("#/components/schemas/")]
| unique[] as $key
| $document.components.schemas[$key] | shapes($key)
| . as {name: $name, schema: $schema}
| "answered\t\($name)",
  ($schema.properties | to_entries[]
    | .key as $member
    | .value as $value
    | (($schema.required // []) | index($member) != null) as $required
    | (if $required and ($value | takes_null) then "null\t\($name)\t\($member)"
       elif ($required | not) and ($value | takes_null | not) then "optional\t\($name)\t\($member)"
       else empty end),
      ($value | held | select(is_array) | select(.items // {} | takes_null | not) | "items\t\($name)\t\($member)"))
