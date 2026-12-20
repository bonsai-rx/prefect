using System.IO;
using System.Linq;

namespace Bonsai.Prefect;

internal sealed class ToolManifestLocationRule : Rule
{
    private const string ManifestPath = "dotnet-tools.json";
    private const string LegacyManifestPath = ".config/dotnet-tools.json";

    public override string Description => $"The tool manifest is '{ManifestPath}' at the root.";

    public override string? Validate(Repo repo)
    {
        if (!repo.ExistsWithExactCase(LegacyManifestPath, isDirectory: false))
            return null;

        return repo.ExistsWithExactCase(ManifestPath, isDirectory: false)
            ? $"Both '{LegacyManifestPath}' and '{ManifestPath}' exist, and the .NET CLI ignores '{ManifestPath}'. " +
              $"Merge their tools into '{ManifestPath}' and delete '{LegacyManifestPath}'."
            : $"File '{LegacyManifestPath}' must be moved to '{ManifestPath}'.";
    }

    public override bool Fixup(Repo repo)
    {
        if (!repo.ExistsWithExactCase(LegacyManifestPath, isDirectory: false) ||
            repo.ExistsWithExactCase(ManifestPath, isDirectory: false))
        {
            return false;
        }

        string legacyPath = repo.GetFullPath(LegacyManifestPath);
        File.Move(legacyPath, repo.GetFullPath(ManifestPath));

        string legacyDirectory = Path.GetDirectoryName(legacyPath)!;
        if (!Directory.EnumerateFileSystemEntries(legacyDirectory).Any())
            Directory.Delete(legacyDirectory);

        return true;
    }
}
