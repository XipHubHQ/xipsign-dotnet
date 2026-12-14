# Lists, out of the document scripts/sdk-document.jq writes, what scripts/generate.sh reads an
# answer's members by: each object schema an answer or a webhook's body holds, by the name
# openapi-generator gives it, as "answered<TAB><name>", and each member such a schema requires and
# lets be null, as "null<TAB><name><TAB><member>". The generator names a schema of the components by
# its key, an object a member holds by its owner's name and the member's, and an object an array
# member holds by those and "inner", unless openapi-generator.yaml's inlineSchemaNameMappings, given
# as $renamed, names it otherwise. Run with the scripts folder as jq's library:
#
#     jq -r -L scripts --argjson renamed <mappings> -f scripts/answers.jq <document>
include "schemas";

# The schema a member holds, past the null it may be.
def held: if (.anyOf? | type) == "array" then .anyOf[0] else . end;

# Each object schema this one is or holds, with the name the generator gives it.
def shapes($given):
  ($renamed[$given] // $given) as $name
  | select((.properties? | type) == "object")
  | {name: $name, schema: .},
    (.properties | to_entries[] | .key as $member | .value | held
      | if .type? == "array" then .items | select(has("$ref") | not) | shapes("\($name)_\($member)_inner")
        else select(has("$ref") | not) | shapes("\($name)_\($member)") end);

. as $document
| ((([.paths[][] | objects | .responses[]] | refs) + ["#/components/schemas/WebhookEvent"]) | reachable($document))
| [.[] | select(startswith("#/components/schemas/")) | ltrimstr("#/components/schemas/")]
| unique[] as $key
| $document.components.schemas[$key] | shapes($key)
| . as {name: $name, schema: $schema}
| "answered\t\($name)",
  ($schema.required // [] | .[] | select($schema.properties[.] | nullable) | "null\t\($name)\t\(.)")
