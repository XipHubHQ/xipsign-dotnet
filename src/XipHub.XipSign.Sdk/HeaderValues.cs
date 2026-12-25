using System;
using System.Globalization;

namespace XipHub.XipSign.Sdk
{
    // Refuses a header's value that holds anything but printable ASCII, from the space to the tilde,
    // which is what the API takes, before a request is made: a line break in one would end the
    // header and start another. scripts/generate.sh has the client check each header a call fills
    // here. The words name the header and never its value.
    internal static class HeaderValues
    {
        internal static void Check(string name, string value)
        {
            foreach (var character in value)
            {
                if (character < ' ' || character > '~')
                {
                    throw new ArgumentException(
                        string.Format(CultureInfo.InvariantCulture, Messages.HeaderUnsendable, name));
                }
            }
        }
    }
}
