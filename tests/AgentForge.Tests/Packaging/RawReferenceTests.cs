using System.Xml.Linq;

namespace AgentForge.Tests.Packaging;

/// <summary>
/// Nothing under <c>src/</c> references <c>AgentForge.Sdk.Raw</c>, by project or by package.
/// </summary>
/// <remarks>
/// Raw exposes the JSON that every other package keeps off its surface, and a consumer asks for it by
/// name. A library that referenced it would hand it to all of its own consumers, and Raw could no
/// longer be retired once its members have typed replacements. Read from the project files, because
/// the compiler drops an unused reference from the assembly while the package still lists it.
/// </remarks>
public sealed class RawReferenceTests
{
    private const string Raw = "AgentForge.Sdk.Raw";

    [Fact]
    public void No_shipped_project_references_the_raw_package()
    {
        string[] projects =
        [
            .. Directory.EnumerateFiles(Path.Combine(RepoRoot(), "src"), "*.csproj", SearchOption.AllDirectories)
                .Where(path => Path.GetFileNameWithoutExtension(path) != Raw),
        ];

        // The other five. An empty src/, or a renamed Raw, would otherwise pass.
        Assert.Equal(5, projects.Length);

        string[] violations =
        [
            .. projects.SelectMany(path => XDocument.Load(path).Descendants()
                .Where(e => e.Name.LocalName is "ProjectReference" or "PackageReference")
                .Select(e => e.Attribute("Include")?.Value ?? "")
                .Where(NamesRaw)
                .Select(include => $"{Path.GetFileNameWithoutExtension(path)} -> {include}")),
        ];

        Assert.True(
            violations.Length == 0,
            $"A shipped library references {Raw}, which hands its JSON to every consumer:\n  "
            + string.Join("\n  ", violations)
            + "\n\nIf a library needs a value Raw exposes, give it a member in AgentForge.Sdk instead.");
    }

    private static bool NamesRaw(string include)
    {
        string name = include.Replace('\\', '/').Split('/')[^1];
        if (name.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase))
        {
            name = name[..^".csproj".Length];
        }

        return string.Equals(name, Raw, StringComparison.OrdinalIgnoreCase)
            || string.Equals(name, "Bennewitz.Ninja." + Raw, StringComparison.OrdinalIgnoreCase);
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
