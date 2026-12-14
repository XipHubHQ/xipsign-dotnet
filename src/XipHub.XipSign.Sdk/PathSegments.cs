using System;
using System.Globalization;

namespace XipHub.XipSign.Sdk
{
    // Refuses an id whose segment would make a call's path another route's: an empty one asks the
    // route above it, as GET /envelopes/ asks for the list, and System.Uri takes a "." or ".."
    // segment out of an https address before it is sent, so that "." asks the same and ".." the
    // route above that. scripts/generate.sh has each call that puts an id in its path check it here,
    // as the generator's ClientUtils writes it, so that null is checked as the empty segment it
    // becomes.
    internal static class PathSegments
    {
        internal static void Check(string segment, string operation)
        {
            if (string.IsNullOrEmpty(segment) || segment == "." || segment == "..")
            {
                throw new ArgumentException(
                    string.Format(CultureInfo.InvariantCulture, Messages.IdMissing, operation));
            }
        }
    }
}
