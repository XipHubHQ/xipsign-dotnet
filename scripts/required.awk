# Holds a model an answer holds to how the API sends its members, as scripts/answers.jq lists them
# from the document. A required member the document lets be null keeps the generator's IsRequired,
# which Newtonsoft reads as present and maybe null, and loses the constructor's check that it isn't
# null. Every other required member is read as present and not null, a member the answer may leave
# out where the document doesn't let it be null as absent or not null, and each item of a list whose
# items the document doesn't let be null by NoNullItems, which refuses a null. A member given a
# JsonProperty keeps what its DataMember says, which Newtonsoft reads no longer: whether it is
# required, and that its default isn't written where the generator says so. scripts/generate.sh
# runs it over each such model, given twice, since the first read finds each member's property:
#
#     NAME=<schema> NULLABLE=<members, a space between> OPTIONAL=<members> ITEMS=<members> COUNTS=<file> awk -f scripts/required.awk <file> <file>
#
# It adds "<members listed> <checks cut> <members held> <optional members listed> <optional members
# held> <lists listed> <lists held>" to the file COUNTS names, and exits 1 where the model isn't the
# schema named, a member listed isn't required, an optional member listed is missing or required, a
# list listed isn't a List, or a check or a DataMember isn't as the generator writes it.

BEGIN {
  listed = split(ENVIRON["NULLABLE"], list, " ")
  for (i = 1; i <= listed; i++) nullable[list[i]] = 1
  optionals = split(ENVIRON["OPTIONAL"], list, " ")
  for (i = 1; i <= optionals; i++) optional[list[i]] = 1
  lists = split(ENVIRON["ITEMS"], list, " ")
  for (i = 1; i <= lists; i++) items[list[i]] = 1
  contract = "    [DataContract(Name = \"" ENVIRON["NAME"] "\")]"
}

FNR == 1 { pass++ }

# The first read: each member's property and its type, by the name its DataMember gives, whether it
# is required and whether its default is written.
pass == 1 && $0 == contract { named++ }
pass == 1 && /^        \[DataMember\(Name = "/ {
  member = $0
  sub(/^        \[DataMember\(Name = "/, "", member)
  sub(/".*$/, "", member)
  required[member] = index($0, ", IsRequired = true,") > 0
  if ($0 ~ /, EmitDefaultValue = true\)\]$/) emits[member] = 1
  else if ($0 ~ /, EmitDefaultValue = false\)\]$/) emits[member] = 0
  else { failed = 1; exit 1 }
  while ((getline line) > 0 && line !~ /^        public /) {}
  sub(/ *[{].*$/, "", line)
  kinds[member] = line
  sub(/^        public /, "", kinds[member])
  sub(/ [^ ]+$/, "", kinds[member])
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
  for (member in optional) {
    if (!(member in required) || required[member]) { failed = 1; exit 1 }
  }
  for (member in items) {
    if (!(member in kinds) || kinds[member] !~ /^List<.+>$/) { failed = 1; exit 1 }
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

# Every other required member is read as present and not null, an optional member listed as absent
# or not null, and a list listed by NoNullItems; a member given a JsonProperty keeps what its
# DataMember says.
/^        \[DataMember\(Name = "/ {
  print
  member = $0
  sub(/^        \[DataMember\(Name = "/, "", member)
  sub(/".*$/, "", member)
  settings = ""
  if (required[member] && !(member in nullable)) {
    settings = "Required = Required.Always"
    held++
  } else if (member in optional) {
    settings = "Required = Required.DisallowNull"
    optionalsHeld++
  } else if ((member in items) && required[member]) {
    settings = "Required = Required.AllowNull"
  }
  if ((settings != "" || (member in items)) && !emits[member]) {
    settings = settings (settings == "" ? "" : ", ") "DefaultValueHandling = DefaultValueHandling.Ignore"
  }
  if (member in items) {
    settings = settings (settings == "" ? "" : ", ") "ItemConverterType = typeof(XipHub.XipSign.Sdk.NoNullItems)"
    listsHeld++
  }
  if (settings != "") print "        [JsonProperty(" settings ")]"
  next
}

{ print }

END {
  if (failed) exit 1
  print listed + 0, cut + 0, held + 0, optionals + 0, optionalsHeld + 0, lists + 0, listsHeld + 0 >> ENVIRON["COUNTS"]
}
