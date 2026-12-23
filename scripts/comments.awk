# Cuts from the doc comments of the C# files openapi-generator writes what says nothing of the SDK: a
# comment says what a name is, takes, does or returns. A file's header keeps the API document's title
# and version alone. An element of a comment goes where it is empty, says its name back, says only a
# type, whether an argument is required or optional or its default, or is the generator's stock words
# for a constructor, ToString or ToJson; a line goes, or loses a sentence, where it is a caveat, an
# example, a link, what a name is for, or not true of the SDK. The generator's words for what a call
# throws are made true, and an operation's summary and description, which the class writes as one
# sentence, are written as the interface writes them. scripts/generate.sh runs it over each C# file the
# generator wrote, given twice, since the first read finds each operation's summary and description:
#
#     COUNTS=<file> awk -v title=<title> -v version=<version> -f scripts/comments.awk <file> <file>
#
# Each cut is counted by its kind, as a line "<kind> <count>" added to the file COUNTS names. It exits
# 1 where a file's header isn't as the generator writes it.

BEGIN {
  # Lines of a summary, remarks or example that go, by their words.
  aside["**IMPORTANT** This will also create an instance of HttpClient, which is less than ideal."] = 1
  aside["Some configuration settings will not be applied without passing an HttpClientHandler."] = 1
  aside["The features affected are: Setting and Retrieving Cookies, Client Certificates, Proxy settings."] = 1
  aside["This interface allows consumers to provide a custom API accessor client."] = 1
  aside["A customized implementation via partial class may reside in another file and may"] = 1
  aside["be excluded from automatic generation via a .openapi-generator-ignore file."] = 1
  aside["by abstracting away from the default (built-in) request framework (e.g. RestSharp)."] = 1
  aside["An example invocation here might be:"] = 1
  aside["ApiKeyPrefix[\"Authorization\"] = \"Bearer\";"] = 1
  aside["\342\200\246 where ApiKey[\"Authorization\"] would then be used to set the value of your bearer token."] = 1
  aside["By default, it's set to ISO 8601 - \"o\", for others see:"] = 1
  aside["https://msdn.microsoft.com/en-us/library/az4se3k1(v=vs.110).aspx"] = 1
  aside["and https://msdn.microsoft.com/en-us/library/8kb3ddd4(v=vs.110).aspx"] = 1
  aside["No validation is done to ensure that the string you're providing is valid"] = 1
  aside["Example: http://localhost:3000/v1/"] = 1
  aside["This helper property simplifies code generation."] = 1
  aside["These settings can be adjusted to accommodate custom serialization rules."] = 1
  aside["At this point, all information for querying the service is known. Here, it is simply"] = 1
  aside["mapped into the a HttpRequestMessage."] = 1
  aside["overriding certificate errors in the scope of a request."] = 1
  aside["OAuth2 workflows should set tokens via AccessToken."] = 1
  aside["JSON MIME examples:"] = 1
  aside["application/json"] = 1
  aside["application/json; charset=UTF8"] = 1
  aside["APPLICATION/JSON"] = 1
  aside["application/vnd.company+json"] = 1
  aside["see https://github.com/OAI/OpenAPI-Specification/blob/master/versions/3.0.0.md#data-types"] = 1
  # Lines that keep what a name is or does and lose the rest.
  shorter["Callback function for handling the validation of remote certificates. Useful for certificate pinning and"] = "Callback function for handling the validation of remote certificates."
  shorter["Implicit conversion of stream to file parameter. Useful for backwards compatibility."] = "Implicit conversion of stream to file parameter."
  shorter["A container for generalized request inputs. This type allows consumers to extend the request functionality"] = "A container for generalized request inputs."
  shorter["Gets or sets the HTTP timeout of ApiClient. Defaults to 100 seconds."] = "Gets or sets the HTTP timeout of ApiClient."
  shorter["If parameter is DateTime, output in a formatted string (default ISO 8601), customizable with Configuration.DateTime."] = "If parameter is DateTime, output in a formatted string (default ISO 8601)."
  # An argument's words that keep what it is and lose a caveat.
  restated["A per-request configuration object. It is assumed that any merge with GlobalConfiguration has been done before calling this method."] = "A per-request configuration object."
  # What an argument or a value is, as its type says it.
  typed["An instance of HttpClient."] = 1
  typed["An instance of Configuration."] = 1
  typed["An instance of the Configuration"] = 1
  refused = "Thrown where the API refuses the call, or its answer can't be read."
}

function trim(s) {
  sub(/^[ \t]+/, "", s)
  sub(/[ \t]+$/, "", s)
  return s
}

# A comment line's words, after its ///.
function words(line, c) {
  c = line
  sub(/^[ \t]*\/\/\/ ?/, "", c)
  return trim(c)
}

# A name or its words, compared without case, punctuation or the words that name no thing.
function norm(s) {
  s = tolower(s)
  sub(/^gets (or|and) sets /, "", s)
  sub(/^gets /, "", s)
  gsub(/[^a-z0-9]+/, " ", s)
  s = " " s " "
  while (match(s, / (the|a|an|of|object|instance) /)) s = substr(s, 1, RSTART) substr(s, RSTART + RLENGTH)
  gsub(/ /, "", s)
  return s
}

# The name a declaration declares: a type's, a member's or a parameter's.
function declared(line, d, i, n, w) {
  d = trim(line)
  if (match(d, /(class|interface|struct|enum) +[A-Za-z_][A-Za-z0-9_]*/)) {
    d = substr(d, RSTART, RLENGTH)
    sub(/^[a-z]+ +/, "", d)
    return d
  }
  i = index(d, "(")
  if (i > 0) d = substr(d, 1, i - 1)
  else sub(/[ \t]*[{=;].*$/, "", d)
  while (gsub(/<[^<>]*>/, "", d)) {}
  d = trim(d)
  n = split(d, w, /[ \t]+/)
  return n ? w[n] : ""
}

# An element's words, from its opening tag to its closing one, across its lines.
function inner(from, to, tag, i, all) {
  all = ""
  for (i = from; i <= to; i++) all = all " " words(block[i])
  all = trim(all)
  sub("^<" tag "[^>]*>", "", all)
  sub("</" tag ">$", "", all)
  return trim(all)
}

function cut(from, to, kind, i) {
  for (i = from; i <= to; i++) keep[i] = 0
  count[kind]++
}

# Decides each element of the block held, then prints what stays and the attributes after it.
function flush(decl, name, i, j, k, m, n, c, tag, text, rest, kept, indent, pname) {
  name = declared(decl)
  for (i = 1; i <= held; i++) {
    keep[i] = 1
    swap[i] = ""
    after_line[i] = ""
  }
  i = 1
  while (i <= held) {
    c = words(block[i])
    tag = ""
    if (match(c, /^<(summary|remarks|example|param|typeparam|returns|return|value|exception)[ >]/)) {
      tag = substr(c, 2, RLENGTH - 2)
    }
    if (tag == "") { i++; continue }
    j = i
    while (j < held && index(words(block[j]), "</" tag ">") == 0) j++
    text = inner(i, j, tag)
    if (tag == "summary" || tag == "remarks" || tag == "example") {
      kept = 0
      for (k = i + 1; k < j; k++) {
        c = words(block[k])
        # An example or remarks inside the element goes where all it holds goes.
        if (c == "<example>" || c == "<remarks>") {
          for (m = k + 1; m < j && words(block[m]) != "</" substr(c, 2); m++) {
            if (words(block[m]) != "" && !(words(block[m]) in aside)) break
          }
          if (m < j && words(block[m]) == "</" substr(c, 2)) {
            for (n = k; n <= m; n++) {
              if (words(block[n]) in aside) count["aside"]++
              keep[n] = 0
            }
            k = m
            continue
          }
        }
        if (c in aside) { keep[k] = 0; count["aside"]++ }
        else if (c in shorter) {
          indent = block[k]
          sub(/\/\/\/.*$/, "", indent)
          swap[k] = indent "/// " shorter[c]
          count["aside"]++
          kept++
        }
        else if (c != "") kept++
      }
      for (k = j - 1; k > i && (!keep[k] || words(block[k]) == ""); k--) keep[k] = 0
      if (i == j && text ~ /^See https:\/\/msdn\.microsoft\.com\/.* for more information\.$/) { cut(i, j, "aside"); i = j + 1; continue }
      if (i == j && text != "") kept = 1
      if (kept == 0) {
        for (k = i; k <= j; k++) keep[k] = 0
        if (text == "") count["empty"]++
        i = j + 1
        continue
      }
    }
    if (text == "") { cut(i, j, "empty"); i = j + 1; continue }
    if (tag == "summary" && (text ~ /^(Initializes|Constructs) a new instance of (the )?<see cref="/ || text == "Empty Constructor." || text == "Constructor with comparer.")) {
      cut(i, j, "constructor"); i = j + 1; continue
    }
    if ((tag == "summary" && (text == "Returns the string presentation of the object" || text == "Returns the JSON string presentation of the object")) ||
        (tag == "returns" && (text == "String presentation of the object" || text == "JSON string presentation of the object"))) {
      cut(i, j, "presentation"); i = j + 1; continue
    }
    if ((tag == "returns" || tag == "return") && (text ~ /^(Task of )?(ApiResponse of )?[A-Za-z]+$/ || text ~ /^Task of ApiResponse \([A-Za-z]+\)$/)) {
      cut(i, j, "type"); i = j + 1; continue
    }
    if ((tag == "param" || tag == "value") && (text in typed)) { cut(i, j, "type"); i = j + 1; continue }
    if (tag == "param") {
      pname = c
      sub(/^<param name="/, "", pname)
      sub(/".*$/, "", pname)
      if (pname == "cancellationToken" && text == "Cancellation Token to cancel the request.") { cut(i, j, "echo"); i = j + 1; continue }
      if (text in restated) {
        indent = block[i]
        sub(/\/\/\/.*$/, "", indent)
        swap[i] = indent "/// <param name=\"" pname "\">" restated[text] "</param>"
        for (k = i + 1; k <= j; k++) keep[k] = 0
        count["aside"]++
        i = j + 1
        continue
      }
      # An optional argument's description is followed by the generator's own full stop: one stays.
      if (text ~ /[.][.]$/) {
        indent = block[i]
        sub(/\/\/\/.*$/, "", indent)
        sub(/[.]$/, "", text)
        swap[i] = indent "/// <param name=\"" pname "\">" text "</param>"
        for (k = i + 1; k <= j; k++) keep[k] = 0
        count["signature"]++
        i = j + 1
        continue
      }
      rest = text
      if (sub(/ ?\((required|optional[^)]*|default to [^)]*)\)\.?$/, "", rest)) {
        rest = trim(rest)
        if (rest == "") { cut(i, j, "signature"); i = j + 1; continue }
        if (norm(rest) == norm(pname)) { cut(i, j, "name"); i = j + 1; continue }
        # An argument the document describes keeps the description alone.
        indent = block[i]
        sub(/\/\/\/.*$/, "", indent)
        swap[i] = indent "/// <param name=\"" pname "\">" rest "</param>"
        for (k = i + 1; k <= j; k++) keep[k] = 0
        count["signature"]++
        i = j + 1
        continue
      }
      if (norm(text) == norm(pname)) { cut(i, j, "name"); i = j + 1; continue }
    }
    if ((tag == "summary" || tag == "value") && name != "" && norm(text) == norm(name)) {
      cut(i, j, "name"); i = j + 1; continue
    }
    if (tag == "exception" && text == "Method needs to be implemented") { cut(i, j, "note"); i = j + 1; continue }
    if (tag == "exception" && text == "Thrown when fails to make API call") {
      swap[i] = block[i]
      sub(/>Thrown when fails to make API call</, ">" refused "<", swap[i])
      count["refusal"]++
      i = j + 1
      continue
    }
    if (tag == "summary" && j == i + 2 && (words(block[i + 1]) in operation)) {
      c = words(block[i + 1])
      indent = block[i + 1]
      sub(/\/\/\/.*$/, "", indent)
      swap[i + 1] = indent "/// " operation[c]
      after_line[j] = indent "/// <remarks>\n" indent "/// " described[c] "\n" indent "/// </remarks>"
      count["operation"]++
    }
    i = j + 1
  }
  for (i = 1; i <= held; i++) {
    if (!keep[i]) continue
    print (swap[i] != "" ? swap[i] : block[i])
    if (after_line[i] != "") print after_line[i]
  }
  for (i = 1; i <= trailing; i++) print attribute[i]
  held = 0
  trailing = 0
}

# The first read: each summary the interface writes on its own line, followed by its remarks, by the
# sentence the class writes them as.
FNR == 1 { pass++ }
pass == 1 {
  c = words($0)
  if (c == "<summary>") { at = 1; next }
  if (at == 1 && $0 ~ /^[ \t]*\/\/\//) { summary = c; at = 2; next }
  if (at == 2 && c == "</summary>") { at = 3; next }
  if (at == 3 && c == "<remarks>") { at = 4; next }
  if (at == 4 && $0 ~ /^[ \t]*\/\/\// && c != "") {
    operation[summary " " c] = summary
    described[summary " " c] = c
  }
  at = 0
  next
}

# The header, as the generator writes it, keeps the title and the version.
FNR == 1 {
  if ($0 != "/*") { failed = 1; exit 1 }
  header = 1
  line = 0
  next
}
header {
  line++
  want[1] = " * " title
  want[2] = " *"
  want[3] = " * No description provided (generated by Openapi Generator https://github.com/openapitools/openapi-generator)"
  want[4] = " *"
  want[5] = " * The version of the OpenAPI document: " version
  want[6] = " * Generated by: https://github.com/openapitools/openapi-generator.git"
  want[7] = " */"
  if ($0 != want[line]) { failed = 1; exit 1 }
  if (line == 7) {
    print "/*"
    print want[1]
    print want[2]
    print want[5]
    print want[7]
    header = 0
    count["header"]++
  }
  next
}

/^[ \t]*\/\/\// {
  if (trailing) flush("")
  block[++held] = $0
  next
}
held && /^[ \t]*\[/ { attribute[++trailing] = $0; next }
held { flush($0) }
{ print }

END {
  if (failed) exit 1
  if (held) flush("")
  for (k in count) print k, count[k] >> ENVIRON["COUNTS"]
}
