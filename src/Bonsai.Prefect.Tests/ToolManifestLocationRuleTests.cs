using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Bonsai.Prefect.Tests;

[TestClass]
public class ToolManifestLocationRuleTests
{
    const string Manifest = "dotnet-tools.json";
    const string LegacyManifest = ".config/dotnet-tools.json";
    const string ManifestContents = """
        {
          "version": 1,
          "isRoot": true,
          "tools": {
            "bonsai.prefect": {
              "version": "0.2.0",
              "commands": [
                "bonsai.prefect"
              ],
              "rollForward": false
            }
          }
        }
        """;

    [TestMethod]
    public void Validate_RootManifest_Passes()
    {
        // A tool manifest at the root of the repository passes.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile(Manifest, ManifestContents);

        ValidationAssert.Passes(fixture.Validate(new ToolManifestLocationRule()));
    }

    [TestMethod]
    public void Validate_LegacyManifest_Fails()
    {
        // A tool manifest in the .config folder must be moved to the root.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile(LegacyManifest, ManifestContents);

        ValidationAssert.FailsWith(
            fixture.Validate(new ToolManifestLocationRule()),
            $"File '{LegacyManifest}' must be moved to '{Manifest}'.");
    }

    [TestMethod]
    public void Validate_BothManifests_Fails()
    {
        // Manifests in both places fail, since the .NET CLI ignores the root manifest.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile(Manifest, ManifestContents);
        fixture.WriteRepositoryFile(LegacyManifest, ManifestContents);

        ValidationAssert.FailsWith(
            fixture.Validate(new ToolManifestLocationRule()),
            $"Both '{LegacyManifest}' and '{Manifest}' exist");
    }

    [TestMethod]
    public void Fixup_LegacyManifest_MovesIntact()
    {
        // The fix moves the manifest to the root with its tools unchanged, and removes the empty folder.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile(LegacyManifest, ManifestContents);

        Assert.IsTrue(fixture.Fixup(new ToolManifestLocationRule()));
        Assert.AreEqual(ManifestContents, fixture.ReadRepositoryFile(Manifest));
        Assert.IsFalse(fixture.RepositoryDirectoryExists(".config"));
        ValidationAssert.Passes(fixture.Validate(new ToolManifestLocationRule()));
    }

    [TestMethod]
    public void Fixup_LegacyFolderOtherFiles_KeepsFolder()
    {
        // The fix keeps the .config folder when it holds other files.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile(LegacyManifest, ManifestContents);
        fixture.WriteRepositoryFile(".config/other.json", "{}");

        Assert.IsTrue(fixture.Fixup(new ToolManifestLocationRule()));
        Assert.IsTrue(fixture.RepositoryFileExists(".config/other.json"));
        Assert.IsTrue(fixture.RepositoryFileExists(Manifest));
    }

    [TestMethod]
    public void Fixup_LegacyFolderHiddenFile_KeepsFolder()
    {
        // The fix keeps the .config folder when it holds only a hidden file.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile(LegacyManifest, ManifestContents);
        fixture.WriteRepositoryFile(".config/.hidden", "");
        fixture.HideRepositoryFile(".config/.hidden");

        Assert.IsTrue(fixture.Fixup(new ToolManifestLocationRule()));
        Assert.IsTrue(fixture.RepositoryFileExists(".config/.hidden"));
        Assert.IsTrue(fixture.RepositoryFileExists(Manifest));
    }

    [TestMethod]
    public void Fixup_BothManifests_LeavesFiles()
    {
        // The fix does not merge manifests, so both files are left for a manual edit.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile(Manifest, "{}");
        fixture.WriteRepositoryFile(LegacyManifest, ManifestContents);

        Assert.IsFalse(fixture.Fixup(new ToolManifestLocationRule()));
        Assert.AreEqual("{}", fixture.ReadRepositoryFile(Manifest));
        Assert.AreEqual(ManifestContents, fixture.ReadRepositoryFile(LegacyManifest));
    }
}
