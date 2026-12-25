#!/bin/sh
# Makes the SDK from openapi.json, the API's document: scripts/sdk-document.jq writes the document
# it is generated from, openapi-generator 7.17.0 generates the client from that with
# openapi-generator.yaml and templates/, and this script holds an answer it can't read to one error,
# reads and writes JSON by the client's settings alone, each value only from JSON of its own kind,
# sends each call once, with no retry policy, leaves an untyped time the string it came as, keeps
# the reader's own error out of what a call throws, keeps an address that is its own credential, and
# a new webhook's secret, out of what a model prints, takes a 204 alone for a call that answers
# nothing, writes FilledKinds.cs from the kinds of filled values, sends a field's value or tick only
# where it is given, has a call refuse an id that would make its path another route's and a header's
# value that isn't printable ASCII, reads a required member of an answer as present and a member
# or a list's item as null only where the document lets it be (scripts/answers.jq,
# scripts/required.awk), cuts the generator's other checks of what the API answers itself
# (scripts/checks.awk), has Multimap say what it doesn't support, has the generated client's
# other refusals and its timeout say what happened and no more, writes the comments' characters
# back and cuts what they say that says nothing of the SDK (scripts/comments.awk), and writes
# ApiVersion.cs from the document's info.version and server.
# Nothing it writes is edited by hand. XipSignClient.cs and the SDK's other own files are left as
# they are. The generator is openapi-generator-cli on the PATH or, where OPENAPI_GENERATOR_JAR names
# one, that jar run by java. Nothing is fetched.
set -eu
cd "$(dirname "$0")/.."

sources=src/XipHub.XipSign.Sdk

generator() {
  if [ -n "${OPENAPI_GENERATOR_JAR:-}" ]; then
    java -jar "$OPENAPI_GENERATOR_JAR" "$@"
  else
    openapi-generator-cli "$@"
  fi
}

found=$(generator version)
if [ "$found" != "7.17.0" ]; then
  echo "scripts/generate.sh takes openapi-generator 7.17.0, and this run has $found." >&2
  exit 1
fi

if ! version=$(jq -er '.info.version | select(test("^[0-9]{4}-[0-9]{2}-[0-9]{2}$"))' openapi.json); then
  echo "openapi.json's info.version is not a day, as 2026-09-26 is." >&2
  exit 1
fi
if ! origin=$(jq -er '.servers | select(length == 1) | .[0].url | select(test("^https://[a-z0-9.-]+$"))' openapi.json); then
  echo "openapi.json's servers aren't one, an https address alone." >&2
  exit 1
fi

work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
jq -L scripts -f scripts/sdk-document.jq openapi.json > "$work/openapi.json"

# The C# files the last run wrote go first, so that one the document no longer makes doesn't stay.
if [ -f .openapi-generator/FILES ]; then
  grep -E '^src/XipHub\.XipSign\.Sdk/[A-Za-z]+/[A-Za-z0-9_]+\.cs$' .openapi-generator/FILES |
    while IFS= read -r file; do
      rm -f "./$file"
    done
fi

generator generate -g csharp -i "$work/openapi.json" -o . -c openapi-generator.yaml

# Writes a generated file with the lines it holds, given whole, replaced once by others. A generator
# that writes them another way, or more than once, stops here.
replace() {
  if ! GENERATED=$2 OWN=$3 awk '
      BEGIN { lines = split(ENVIRON["GENERATED"], want, "\n") }
      !at && $0 == want[1] {
        if (lines == 1) { print ENVIRON["OWN"]; replaced++ } else { at = 1 }
        next
      }
      at {
        if ($0 != want[++at]) exit 1
        if (at == lines) { print ENVIRON["OWN"]; replaced++; at = 0 }
        next
      }
      { print }
      END { exit replaced != 1 }
    ' "$1" > "$work/replaced"; then
    echo "openapi-generator wrote $1 another way: see how to $4." >&2
    exit 1
  fi
  cat "$work/replaced" > "$1"
}

# The generator reads a successful answer that is empty or null as nothing at all, and for one it
# can't read throws the JSON library's words, which may quote the answer, under status 500. Each is
# one error instead, with the answer's status and nothing of the answer. The answer is read by the
# client's settings alone (Json.Read), where JsonConvert would start from the host app's
# JsonConvert.DefaultSettings.
replace "$sources/Client/ApiClient.cs" \
'            // at this point, it must be a model (json)
            try
            {
                return JsonConvert.DeserializeObject(await response.Content.ReadAsStringAsync().ConfigureAwait(false), type, _serializerSettings);
            }
            catch (Exception e)
            {
                throw new ApiException(500, e.Message);
            }' \
'            // at this point, it must be a model (json)
            object answer = null;
            try
            {
                answer = XipHub.XipSign.Sdk.Json.Read(await response.Content.ReadAsStringAsync().ConfigureAwait(false), type, _serializerSettings);
            }
            catch (Exception)
            {
                // Nothing of what failed is kept: it may quote the answer.
            }
            return answer ?? throw new ApiException((int)response.StatusCode, XipHub.XipSign.Sdk.Messages.AnswerUnreadable);' \
  "hold an unreadable answer to one error"

# A header's value a call fills, such as an Idempotency-Key, is printable ASCII, or the call is
# refused before its request is made (HeaderValues): TryAddWithoutValidation keeps a line break.
replace "$sources/Client/ApiClient.cs" \
'                        request.Headers.TryAddWithoutValidation(headerParam.Key, value);' \
'                        XipHub.XipSign.Sdk.HeaderValues.Check(headerParam.Key, value);
                        request.Headers.TryAddWithoutValidation(headerParam.Key, value);' \
  "refuse a header's value that isn't printable ASCII"

# A body is written by the client's settings alone (Json.Write), as its answer is read.
replace "$sources/Client/ApiClient.cs" \
'                return JsonConvert.SerializeObject(obj, _serializerSettings);' \
'                return XipHub.XipSign.Sdk.Json.Write(obj, _serializerSettings);' \
  "write a body by the client's settings alone"

# A string that looks like a time stays a string where a member takes any value, such as a refusal's
# details or a field's value. A member that is a string, a boolean, a whole number or a time is read
# only from JSON's value of that kind, a time only in RFC 3339's form (StrictValues).
replace "$sources/Client/ApiClient.cs" \
'        public JsonSerializerSettings SerializerSettings { get; set; } = new JsonSerializerSettings
        {' \
'        public JsonSerializerSettings SerializerSettings { get; set; } = new JsonSerializerSettings
        {
            DateParseHandling = DateParseHandling.None,
            Converters = { new XipHub.XipSign.Sdk.StrictValues() },' \
  "read each value only from JSON of its own kind"

# Each call is sent once. The generator would send it through a retry policy a caller could set
# (RetryConfiguration, which .openapi-generator-ignore leaves out, by Polly, which the project's
# template removes), but an HttpClient doesn't send a request twice, and a failure to send one came
# out under the policy as another error.
replace "$sources/Client/ApiClient.cs" \
'using System.Net.Http.Headers;
using Polly;' \
'using System.Net.Http.Headers;' \
  "send each call once, with no retry policy"
replace "$sources/Client/ApiClient.cs" \
'                HttpResponseMessage response;
                if (RetryConfiguration.AsyncRetryPolicy != null)
                {
                    var policy = RetryConfiguration.AsyncRetryPolicy;
                    var policyResult = await policy
                        .ExecuteAndCaptureAsync(() => _httpClient.SendAsync(req, finalToken))
                        .ConfigureAwait(false);
                    response = (policyResult.Outcome == OutcomeType.Successful) ?
                        policyResult.Result : new HttpResponseMessage()
                        {
                            ReasonPhrase = policyResult.FinalException.ToString(),
                            RequestMessage = req
                        };
                }
                else
                {
                    response = await _httpClient.SendAsync(req, finalToken).ConfigureAwait(false);
                }' \
'                HttpResponseMessage response = await _httpClient.SendAsync(req, finalToken).ConfigureAwait(false);' \
  "send each call once, with no retry policy"

# An error keeps a refusal of the API's and nothing of any other answer: the generator's own factory
# throws what Refusals gives, where it quoted the whole answer.
replace "$sources/Client/Configuration.cs" \
'                return new ApiException(status,
                    string.Format("Error calling {0}: {1}", methodName, response.RawContent),
                    response.RawContent, response.Headers);' \
'                return Refusals.Thrown(methodName, response);' \
  "keep a refusal and nothing of any other answer"

# A call that answers nothing is answered by a 204 alone (scripts/sdk-document.jq): the generator
# would read its empty body as an answer it can't read, and take any other success, as a gateway's
# own page answers, for done. Such a call's answer is an object, which no other call's is.
replace "$sources/Client/ApiClient.cs" \
'        internal async Task<object> Deserialize(HttpResponseMessage response, Type type)
        {' \
'        internal async Task<object> Deserialize(HttpResponseMessage response, Type type)
        {
            if (type == typeof(object))
            {
                return response.StatusCode == System.Net.HttpStatusCode.NoContent
                    ? (object)null
                    : throw new ApiException((int)response.StatusCode, XipHub.XipSign.Sdk.Messages.AnswerUnreadable);
            }' \
  "take a 204 alone for a call that answers nothing"

# The server, which the document gives no description, is listed with none, where the generator
# writes words of its own.
replace "$sources/Client/Configuration.cs" \
"                        {\"url\", \"$origin\"},
                        {\"description\", \"No description provided\"}," \
"                        {\"url\", \"$origin\"}," \
  "list the server with no description"

# An address an answer holds that reads or opens what it names with no key is its own credential, and
# so is a new webhook's secret: printing the model writes it as *, and JSON keeps it whole. A log
# that takes an object apart reads its members, which nothing here can stop: the comments say so.
for address in SealedCopyDownload:Url SigningSession:EmbedUrl DraftCreated:PrepareUrl SigningRequestDocumentsInnerLink:Url \
  WebhookCreated:Secret; do
  model=${address%%:*}
  member=${address#*:}
  replace "$sources/Model/$model.cs" \
"            sb.Append(\"  $member: \").Append($member).Append(\"\\n\");" \
"            sb.Append(\"  $member: \").Append($member == null ? null : \"*\").Append(\"\\n\");" \
    "keep $model's $member from being printed"
  replace "$sources/Model/$model.cs" \
'        public override string ToString()' \
"        /// <summary>
        /// The model as text, with $member written as *. A log that takes the object apart, as
        /// Serilog's {@...} does, reads every property and writes $member whole.
        /// </summary>
        public override string ToString()" \
    "say what printing $model's $member doesn't reach"
done

replace "$sources/Client/ApiResponse.cs" \
'        public string RawContent { get; }' \
"        /// <summary>
        /// The answer's body as it came. It may hold a secret or a link that opens a document, which
        /// a log that takes this object apart writes whole.
        /// </summary>
        public string RawContent { get; }" \
  "say what an answer's body may hold"

# A field's value is sent only where it is given: four kinds of field take none, and no kind takes
# null, where the generator writes a member of any type as null when it isn't set. So are a text and
# a tick a signer fills in: a field that takes a text takes no tick, and one that takes a tick no
# text.
for member in CreateEnvelopeFieldsInner:value SignSigningRequestFieldsInner:text \
    SignSigningRequestFieldsInner:checked; do
  replace "$sources/Model/${member%:*}.cs" \
"        [DataMember(Name = \"${member#*:}\", EmitDefaultValue = true)]" \
"        [DataMember(Name = \"${member#*:}\", EmitDefaultValue = false)]" \
    "send a field's ${member#*:} only where it is given"
done

# The generator writes a signing request's time zone as VarTimeZone, for .NET's type of that name,
# which a property may share. It takes no mapping there, so the name is put back.
zoned=$sources/Model/SignSigningRequest.cs
if ! grep -q -F 'public string VarTimeZone {' "$zoned"; then
  echo "openapi-generator named a signing request's time zone another way: see whether it still needs renaming." >&2
  exit 1
fi
sed -e 's/VarTimeZone/TimeZone/g' -e 's/varTimeZone/timeZone/g' "$zoned" > "$work/zoned"
cat "$work/zoned" > "$zoned"

# The generator's own checks of a required parameter go, since the API answers each itself, but an
# id's: an id whose path segment is empty, "." or ".." asks another route, so the call refuses it as
# it goes into the path. Each id the generator puts in a path has its check, and no other check stays.
api=$sources/Api/XipSignApi.cs
if ! COUNTS="$work/checks" awk -f scripts/checks.awk "$api" > "$work/api"; then
  echo "openapi-generator wrote a required parameter's check another way: see how to cut it." >&2
  exit 1
fi
cat "$work/api" > "$api"
read -r checked dropped < "$work/checks"
ids=$(grep -c -F 'localVarRequestOptions.PathParameters.Add("id", XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id)); // path parameter' "$api" || true)
paths=$(grep -c -F 'PathParameters.Add(' "$api" || true)
if [ "$checked" -eq 0 ] || [ "$checked" != "$ids" ] || [ "$paths" != "$ids" ] || [ "$dropped" -eq 0 ] ||
  grep -n -F 'Missing required parameter' "$api"; then
  echo "openapi-generator put $paths parameters in paths, $ids of them ids, and scripts/checks.awk checked $checked: see how each is checked." >&2
  exit 1
fi

# The generator's Multimap answers three of the dictionary's members it doesn't support by saying
# they are yet to be written. Each throws what says it isn't supported.
multimap=$sources/Client/Multimap.cs
if ! awk '
    $0 == "            throw new NotImplementedException();" { print "            throw new NotSupportedException();"; n++; next }
    { print }
    END { exit n != 3 }
  ' "$multimap" > "$work/multimap"; then
  echo "openapi-generator wrote Multimap's unsupported members another way: see how to say so." >&2
  exit 1
fi
cat "$work/multimap" > "$multimap"

# The generator's client refuses a proxy, certificates or cookies where it was given no handler to
# set them on, and sends the caller to a constructor that takes one, which XipSignClient doesn't
# have; it says a server's variable must be a list's type name; and on a timeout of its own it
# throws words of its own, "was timeout", with the request's address. Each says what happened and no
# more, the timeout in the words of the cancellation it caught, a TimeoutException within it.
# XipSignClient's calls are timed by their HttpClient alone, which says a timeout was one.
apiclient=$sources/Client/ApiClient.cs
if ! awk '
    index($0, " not supported when the client is explicitly created without an HttpClientHandler, use the proper constructor.\");") {
      sub(/, use the proper constructor\."\);$/, ".\");"); n++
    }
    { print }
    END { exit n != 3 }
  ' "$apiclient" > "$work/apiclient"; then
  echo "openapi-generator wrote its refusals of a proxy, certificates or cookies another way: see how to have each say what happened alone." >&2
  exit 1
fi
cat "$work/apiclient" > "$apiclient"
replace "$apiclient" \
'                    throw new TaskCanceledException($"[{req.Method}] {req.RequestUri} was timeout.",' \
'                    throw new TaskCanceledException(original.Message,' \
  "throw a timeout of its own in the words of the cancellation it caught"
replace "$sources/Client/Configuration.cs" \
'                            throw new InvalidOperationException($"The variable `{variable.Key}` in the server URL has invalid value #{inputVariables[variable.Key]}. Must be {(List<string>)serverVariables["enum_values"]}");' \
'                            throw new InvalidOperationException($"The variable `{variable.Key}` in the server URL has invalid value #{inputVariables[variable.Key]}.");' \
  "have the refusal of a server's variable say what happened alone"

# Each member of an answer is read as the API sends it, which scripts/answers.jq lists from the
# document. The API sends some required members as null, such as an unsealed envelope's sealed_copy
# and a last page's next_cursor: Newtonsoft reads each as present and maybe null, as the generator's
# IsRequired has it, and no constructor refuses its null. Every other required member is read as
# present and not null, a member the API may leave out and never sends as null, such as a refusal's
# valid_versions, as absent or not null, and an item of a list as null only where the document lets
# it be (NoNullItems).
renamed=$(awk '
  /^inlineSchemaNameMappings:$/ { inside = 1; next }
  inside && /^  [A-Za-z0-9_]+: [A-Za-z0-9_]+$/ { split(substr($0, 3), pair, ": "); printf "%s\"%s\": \"%s\"", (n++ ? ", " : ""), pair[1], pair[2]; next }
  { inside = 0 }
' openapi-generator.yaml)
jq -r -L scripts --argjson renamed "{$renamed}" -f scripts/answers.jq "$work/openapi.json" > "$work/answers"
grep '^answered' "$work/answers" | cut -f 2 > "$work/answered"
: > "$work/required"
while IFS= read -r name; do
  model=$(grep -l -x -F "    [DataContract(Name = \"$name\")]" "$sources"/Model/*.cs || true)
  if [ -z "$model" ] || [ "$(printf '%s\n' "$model" | wc -l)" -ne 1 ]; then
    echo "openapi-generator named the answer's schema $name another way: see how scripts/answers.jq names it." >&2
    exit 1
  fi
  nullable=$(awk -F '\t' -v name="$name" '$1 == "null" && $2 == name { printf "%s ", $3 }' "$work/answers")
  optional=$(awk -F '\t' -v name="$name" '$1 == "optional" && $2 == name { printf "%s ", $3 }' "$work/answers")
  items=$(awk -F '\t' -v name="$name" '$1 == "items" && $2 == name { printf "%s ", $3 }' "$work/answers")
  if ! NAME="$name" NULLABLE="$nullable" OPTIONAL="$optional" ITEMS="$items" COUNTS="$work/required" \
    awk -f scripts/required.awk "$model" "$model" > "$work/model"; then
    echo "$model isn't the schema $name as scripts/answers.jq reads it: see how the generator wrote it." >&2
    exit 1
  fi
  cat "$work/model" > "$model"
done < "$work/answered"
listed=$(grep -c '^null' "$work/answers" || true)
optionals_listed=$(grep -c '^optional' "$work/answers" || true)
lists_listed=$(grep -c '^items' "$work/answers" || true)
if ! awk -v listed="$listed" -v optional="$optionals_listed" -v items="$lists_listed" '
    { found += $1; cut += $2; held += $3; optionals += $4; optionalsHeld += $5; lists += $6; listsHeld += $7 }
    END {
      exit !(found == listed && listed > 0 && cut > 0 && held > 0 &&
        optionals == optional && optionalsHeld == optional && lists == items && listsHeld == items && items > 0)
    }
  ' "$work/required"; then
  echo "scripts/required.awk didn't find each member the document lets be null or leave out, or each list: see how the generator wrote the answers." >&2
  exit 1
fi

# The generator writes a comment's characters, and the package's description, as entities. XML needs
# three of them inside /// comments, which stay; the rest are written back. Its own notes of work to
# do are left out.
grep -E '^src/.*\.cs(proj)?$' .openapi-generator/FILES > "$work/files"
while IFS= read -r file; do
  case $file in
    *.csproj) whole=1 ;;
    *) whole=0 ;;
  esac
  awk -v whole="$whole" '
    /^[ \t]*\/\/ (TODO|Todo)[: ]/ { next }
    /^[ \t]*\/[*]/ { inside = 1 }
    whole == 1 || inside || /^[ \t]*\/\// {
      gsub(/&#39;/, "\047")
      gsub(/&quot;/, "\"")
      gsub(/&#x60;/, "`")
      gsub(/&#x3D;/, "=")
    }
    /[*]\// { inside = 0 }
    { print }
  ' "$file" > "$work/entities"
  cat "$work/entities" > "$file"
done < "$work/files"

# What a comment says that says nothing of the SDK goes, counted by its kind: a kind that cuts
# nothing means the generator writes its comments another way.
title=$(jq -er '.info.title' "$work/openapi.json")
: > "$work/counts"
grep -E '^src/.*\.cs$' .openapi-generator/FILES > "$work/sources"
while IFS= read -r file; do
  if ! COUNTS="$work/counts" awk -v title="$title" -v version="$version" -f scripts/comments.awk "$file" "$file" > "$work/comments"; then
    echo "openapi-generator wrote $file's header another way: see how to keep its title and version." >&2
    exit 1
  fi
  cat "$work/comments" > "$file"
done < "$work/sources"
for kind in header empty name signature constructor presentation type echo aside note refusal operation; do
  if ! awk -v kind="$kind" '$1 == kind { n += $2 } END { exit n == 0 }' "$work/counts"; then
    echo "scripts/comments.awk cut nothing of the kind $kind: see how the generator writes its comments." >&2
    exit 1
  fi
done
# The stock words it cuts are gone, as is every dash and ellipsis a reader would see.
if grep -r -n --exclude-dir=bin --exclude-dir=obj -E '^[[:space:]]*///.*(Gets or Sets ([A-Z][A-Za-z]*|additional properties)$|Initializes a new instance|presentation of the object|Thrown when fails|[(](required|optional)|IMPORTANT|microsoft[.]com|RestSharp)' src ||
  grep -r -n --exclude-dir=bin --exclude-dir=obj -E 'No description provided|Generated by|NotImplementedException' src ||
  grep -r -n --exclude-dir=bin --exclude-dir=obj -E "$(printf '\342\200\223|\342\200\224|\342\200\246')" src; then
  echo "openapi-generator wrote a comment scripts/comments.awk doesn't cut, a dash or an ellipsis: see how to leave it out." >&2
  exit 1
fi

# The generator's reader for a two-shape answer puts the whole answer in what it throws, and no call
# has one.
if grep -n -E ': AbstractOpenAPISchema' "$sources"/Model/*.cs; then
  echo "openapi-generator wrote a two-shape answer: see how to read it." >&2
  exit 1
fi
# Nothing the SDK holds writes to a log, and no entity reaches a reader.
if grep -r -n -E '(Console|Debug|Trace)[.]Write|TODO|Todo|FIXME' src; then
  echo "openapi-generator wrote a log line or a note of work to do: see how to leave it out." >&2
  exit 1
fi
if grep -r -n -E '&(#[0-9]+|#x[0-9A-Fa-f]+|quot|apos);' src ||
  grep -r -n -E '&(lt|gt|amp);' src | grep -v -E '^[^:]+:[0-9]+:[[:space:]]*///'; then
  echo "openapi-generator wrote an HTML entity a reader would see: see how to write it back." >&2
  exit 1
fi

# Each kind of value a signing request shows as filled in, with its members, as the mark
# scripts/sdk-document.jq leaves holds them, which FilledValues.cs reads by.
if ! kinds=$(jq -er '.components.schemas.SigningRequest.properties.filled.items.properties.value."x-xipsign-kinds"
    | select(length > 0) | .[] | "            { \"\(.kind)\", new[] { \([.members[] | "\"\(.)\""] | join(", ")) } },"' "$work/openapi.json"); then
  echo "scripts/sdk-document.jq marked no kind of filled value: see how to read one." >&2
  exit 1
fi
# FilledValues.cs reads each of these members: a filled value of another is looked at first.
if ! jq -e '.components.schemas.SigningRequest.properties.filled.items.properties.value.properties
    | keys == ["checked", "day", "kind", "mark_sha256", "name", "signer", "text"]' "$work/openapi.json" > /dev/null; then
  echo "openapi.json's filled values hold other members: see how FilledValues.cs reads each." >&2
  exit 1
fi
cat > "$sources/FilledKinds.cs" <<EOF
// Written by scripts/generate.sh from the kinds of openapi.json's filled values.

using System;
using System.Collections.Generic;

namespace XipHub.XipSign.Sdk
{
    // Each kind of value a signing request shows as filled in, and the members it holds beside its
    // kind.
    internal static class FilledKinds
    {
        internal static readonly Dictionary<string, string[]> Members = new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
$kinds
        };
    }
}
EOF

cat > "$sources/ApiVersion.cs" <<EOF
// Written by scripts/generate.sh from openapi.json's info.version and server.

namespace XipHub.XipSign.Sdk
{
    /// <summary>
    /// The version of XipSign's API this SDK is generated from, which every request names in its
    /// Xip-Version header.
    /// </summary>
    public static class ApiVersion
    {
        /// <summary>The version, the day the API's document names it by.</summary>
        public const string Value = "$version";
    }

    // Where XipSign's API answers.
    internal static class Origins
    {
        internal const string Production = "$origin";
    }
}
EOF
