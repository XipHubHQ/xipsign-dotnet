using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Xunit;

namespace XipHub.XipSign.Sdk.Tests;

// The README's samples are the files XipHub.XipSign.Sdk.Samples builds, for netstandard2.0 at C# 7.3
// as a .NET Framework project builds them, so that a sample that doesn't build there fails the
// build: each block of the README, in order, is one of those files byte for byte, and every block is
// one of them.
public class SamplesSpecs
{
    private static readonly string[] Samples = { "SendADocument.cs", "VerifyAWebhook.cs" };

    [Fact]
    public void EachBlockOfTheReadmeIsASampleTheSamplesProjectBuilds()
    {
        var readme = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "README.md"));
        var blocks = Regex.Matches(readme, "^```csharp\n(.*?)^```$", RegexOptions.Multiline | RegexOptions.Singleline)
            .Select(block => block.Groups[1].Value)
            .ToList();
        var files = Samples
            .Select(name => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "samples", name)))
            .ToList();

        Assert.Equal(files, blocks);
        Assert.Equal(blocks.Count * 2, Regex.Matches(readme, "^```", RegexOptions.Multiline).Count);
    }
}
