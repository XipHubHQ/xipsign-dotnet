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
            { "text", new[] { "text" } },
            { "day", new[] { "day" } },
            { "checkbox", new[] { "checked" } },
            { "file", new[] { "name" } },
            { "mark", new[] { "mark_sha256", "signer" } },
        };
    }
}
