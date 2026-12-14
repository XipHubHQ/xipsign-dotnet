# Holds a model an answer holds to how the API sends its required members. A member the document lets
# be null, which scripts/answers.jq lists, keeps the generator's IsRequired, which Newtonsoft reads as
# present and maybe null, and loses the constructor's check that it isn't null. Every other required
# member is read as present and not null. scripts/generate.sh runs it over each such model, given
# twice, since the first read finds each member's property:
#
#     NAME=<schema> NULLABLE=<members, a space between> COUNTS=<file> awk -f scripts/required.awk <file> <file>
#
# It adds "<members listed> <checks cut> <members held>" to the file COUNTS names, and exits 1 where
# the model isn't the schema named, a member listed isn't required, or a check isn't as the
# generator writes it.

BEGIN {
  listed = split(ENVIRON["NULLABLE"], list, " ")
  for (i = 1; i <= listed; i++) nullable[list[i]] = 1
  contract = "    [DataContract(Name = \"" ENVIRON["NAME"] "\")]"
}

FNR == 1 { pass++ }

# The first read: each member's property, by the name its DataMember gives.
pass == 1 && $0 == contract { named++ }
pass == 1 && /^        \[DataMember\(Name = "/ {
  member = $0
  sub(/^        \[DataMember\(Name = "/, "", member)
  sub(/".*$/, "", member)
  required[member] = index($0, ", IsRequired = true,") > 0
  while ((getline line) > 0 && line !~ /^        public /) {}
  sub(/ *[{].*$/, "", line)
  sub(/^.* /, "", line)
  property[member] = tolower(substr(line, 1, 1)) substr(line, 2)
  next
}
pass == 1 { next }

FNR == 1 {
  if (named != 1) { failed = 1; exit 1 }
  for (member in nullable) {
    if (!(member in required) || !required[member]) { failed = 1; exit 1 }
    unchecked[property[member]] = 1
  }
}

# A member the API sends as null keeps no check that it isn't.
/^            \/\/ to ensure "[A-Za-z0-9]+" is required \(not null\)$/ {
  name = $0
  sub(/^.*ensure "/, "", name)
  sub(/".*$/, "", name)
  if (name in unchecked) {
    want[1] = "            if (" name " == null)"
    want[2] = "            {"
    want[3] = "                throw new ArgumentNullException(\"" name " is a required property for "
    want[4] = "            }"
    for (i = 1; i <= 4; i++) {
      if ((getline line) <= 0 || (i == 3 ? index(line, want[i]) != 1 : line != want[i])) { failed = 1; exit 1 }
    }
    cut++
    next
  }
}

# Every other required member is read as present and not null.
/^        \[DataMember\(Name = "[^"]+", IsRequired = true,/ {
  print
  member = $0
  sub(/^        \[DataMember\(Name = "/, "", member)
  sub(/".*$/, "", member)
  if (!(member in nullable)) {
    print "        [JsonProperty(Required = Required.Always)]"
    held++
  }
  next
}

{ print }

END {
  if (failed) exit 1
  print listed + 0, cut + 0, held + 0 >> ENVIRON["COUNTS"]
}
