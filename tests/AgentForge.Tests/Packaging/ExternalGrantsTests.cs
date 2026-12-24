using System.Text.RegularExpressions;
using Bennewitz.Ninja.Testing;

namespace AgentForge.Tests.Packaging;

/// <summary>
/// <c>AssemblyInfo.InternalsVisibleTo.External.cs</c> grants internals to the test assemblies
/// <see cref="AgentForgeExternalFriends"/> names, and to nothing else outside this repository.
/// </summary>
/// <remarks>
/// ⛔ A grant to a product assembly is a contract nobody can see: the product compiles against
/// members that no documentation, public-surface baseline or version number covers. What a product
/// needs is public, or comes through <c>AgentForge.Sdk.Raw</c>.
/// </remarks>
public sealed class ExternalGrantsTests
{
    private const string ExternalFile = "AssemblyInfo.InternalsVisibleTo.External.cs";

    [Fact]
    public void Every_external_grant_names_an_allowed_test_assembly()
    {
        string[] granted =
        [
            .. File.ReadLines(Path.Combine(RepoRoot(), ExternalFile))
                .Where(line => !line.TrimStart().StartsWith("//", StringComparison.Ordinal))
                .SelectMany(line => Regex.Matches(line, "InternalsVisibleTo\\(\"([^\"]+)\"\\)").Select(m => m.Groups[1].Value))
                .Order(StringComparer.Ordinal),
        ];

        // Equal, not a subset: a name on the list with no grant is a stale promise, and an empty
        // read of the file would pass a subset check.
        Assert.Equal(AgentForgeExternalFriends.TestAssemblies.Order(StringComparer.Ordinal), granted);
        Assert.All(granted, name => Assert.EndsWith(".Tests", name, StringComparison.Ordinal));
    }

    private static string RepoRoot()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);

        while (directory is not null && !Directory.EnumerateFiles(directory.FullName, "*.slnx").Any())
        {
            directory = directory.Parent;
        }

        Assert.NotNull(directory);
        return directory.FullName;
    }
}
