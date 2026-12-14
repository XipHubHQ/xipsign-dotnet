# What scripts/sdk-document.jq and scripts/answers.jq read a document by, which each includes.

# Each $ref a value holds.
def refs: [.. | objects | ."$ref"? | strings];

# The references a list of references leads to, the ones themselves among them.
def reachable($document):
  {seen: [], todo: .}
  | until(.todo == [];
      .todo[0] as $ref
      | .todo |= .[1:]
      | if (.seen | index($ref)) != null then .
        else .seen += [$ref] | .todo += ($document | getpath($ref | ltrimstr("#/") | split("/")) | refs)
        end)
  | .seen;

# The schema a reference names.
def named($document): . as $ref | $document | getpath($ref | ltrimstr("#/") | split("/"));

# Whether a member's schema lets it be null, as anyOf a schema and null or as a list of types.
def nullable: ((.anyOf? // []) | any(.type? == "null")) or ((.type? | type) == "array" and (.type | index("null")) != null);
