# Cuts from Api/XipSignApi.cs the generator's own checks of a required parameter, since the API
# answers each itself, but an id's, which becomes a check of the id as it goes into the path: an id
# whose segment is empty, as null's is, or "." or "..", would ask another route, since System.Uri
# removes a dot segment. scripts/generate.sh runs it:
#
#     COUNTS=<file> awk -f scripts/checks.awk src/XipHub.XipSign.Sdk/Api/XipSignApi.cs
#
# It writes "<ids checked> <checks cut>" to the file COUNTS names, and exits 1 where a check isn't as
# the generator writes it.

/^            \/\/ verify the required parameter '[A-Za-z]+' is set$/ {
  name = $0
  sub(/^.*parameter '/, "", name)
  sub(/' is set$/, "", name)
  if ((getline test) <= 0 || test != "            if (" name " == null)") { failed = 1; exit 1 }
  call = "                throw new XipHub.XipSign.Sdk.Client.ApiException(400, \"Missing required parameter '" name "' when calling XipSignApi->"
  if ((getline thrown) <= 0 || index(thrown, call) != 1 || thrown !~ /->[A-Za-z]+"\);$/) { failed = 1; exit 1 }
  if ((getline blank) <= 0 || blank != "") { failed = 1; exit 1 }
  if (name == "id") {
    operation = thrown
    sub(/^.*XipSignApi->/, "", operation)
    sub(/"\);$/, "", operation)
    print "            // An id whose segment is empty, \".\" or \"..\" would ask another route: System.Uri removes a dot segment."
    print "            XipHub.XipSign.Sdk.PathSegments.Check(XipHub.XipSign.Sdk.Client.ClientUtils.ParameterToString(id), \"" operation "\");"
    print ""
    checked++
  } else {
    dropped++
  }
  next
}
{ print }

END {
  if (failed) exit 1
  print checked + 0, dropped + 0 > ENVIRON["COUNTS"]
}
