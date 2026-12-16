using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Bonsai.Prefect.Tests;

[TestClass]
public class RulesetTests
{
    const string ProjectName = "Example";

    [TestMethod]
    public void FileContent_MatchingFile_Passes()
    {
        // A repository file identical to its template file passes the content check.
        using ValidationFixture fixture = new();
        fixture.WriteTemplateFile("config.json", "{}");
        fixture.WriteRepositoryFile("config.json", "{}");

        ValidationAssert.Passes(fixture.Validate(ProjectName));
    }

    [TestMethod]
    public void FileContent_DifferentFile_Fails()
    {
        // A repository file that differs from its template file fails the content check.
        using ValidationFixture fixture = new();
        fixture.WriteTemplateFile("config.json", "{}");
        fixture.WriteRepositoryFile("config.json", "[]");

        ValidationAssert.Fails(fixture.Validate(ProjectName), "Contents of 'config.json' do not match the reference.");
    }

    [TestMethod]
    public void FileContent_MissingFile_Fails()
    {
        // A template file missing from the repository is reported as missing.
        using ValidationFixture fixture = new();
        fixture.WriteTemplateFile("config.json", "{}");

        ValidationAssert.Fails(fixture.Validate(ProjectName), "File 'config.json' must exist.");
    }

    [TestMethod]
    public void FileContent_DifferentLineEndings_Passes()
    {
        // A text file that differs from its template file only in line endings passes the content check.
        using ValidationFixture fixture = new();
        fixture.WriteTemplateFile("global.json", "{\r\n  \"sdk\": {}\r\n}\r\n");
        fixture.WriteRepositoryFile("global.json", "{\n  \"sdk\": {}\n}\n");

        ValidationAssert.Passes(fixture.Validate(ProjectName));
    }

    [TestMethod]
    public void FileContent_BinaryDifferentLineEndings_Fails()
    {
        // A binary file is compared byte for byte, so different line endings fail the content check.
        using ValidationFixture fixture = new();
        fixture.WriteTemplateFile("data.bin", "\0header\r\nbody");
        fixture.WriteRepositoryFile("data.bin", "\0header\nbody");

        ValidationAssert.Fails(fixture.Validate(ProjectName), "Contents of 'data.bin' do not match the reference.");
    }

    [TestMethod]
    public void IgnoredContent_DifferentFile_Passes()
    {
        // A file listed in .prefect-ignore-content only needs to exist, whatever its contents.
        using ValidationFixture fixture = new();
        fixture.WriteTemplateFile(".prefect-ignore-content", "config.json");
        fixture.WriteTemplateFile("config.json", "{}");
        fixture.WriteRepositoryFile("config.json", "[]");

        ValidationAssert.Passes(fixture.Validate(ProjectName));
    }

    [TestMethod]
    public void EmptyTemplateFile_DifferentFile_Passes()
    {
        // An empty template file only requires the file to exist in the repository.
        using ValidationFixture fixture = new();
        fixture.WriteTemplateFile("device.yml");
        fixture.WriteRepositoryFile("device.yml", "device: Example");

        ValidationAssert.Passes(fixture.Validate(ProjectName));
    }

    [TestMethod]
    public void FileExists_ExactCasingTracked_Passes()
    {
        // A tracked file with the same casing as its template path passes.
        using ValidationFixture fixture = new();
        fixture.WriteTemplateFile("docs/README.md");
        fixture.WriteRepositoryFile("docs/README.md", "# Example");
        fixture.StageRepositoryFiles();

        ValidationAssert.Passes(fixture.Validate(ProjectName));
    }

    [TestMethod]
    public void FileExists_HiddenUntracked_Passes()
    {
        // An untracked hidden file with the same casing as its template path passes, as dot-files are on Linux.
        using ValidationFixture fixture = new();
        fixture.WriteTemplateFile("config.json");
        fixture.WriteRepositoryFile("config.json", "{}");
        fixture.HideRepositoryFile("config.json");

        ValidationAssert.Passes(fixture.Validate(ProjectName));
    }

    [TestMethod]
    public void FileExists_DifferentCasingUntracked_Fails()
    {
        // An untracked file whose folder differs in case from the template path fails.
        using ValidationFixture fixture = new();
        fixture.WriteTemplateFile("docs/README.md");
        fixture.WriteRepositoryFile("Docs/README.md", "# Example");

        ValidationAssert.FailsStartingWith(fixture.Validate(ProjectName), "File 'docs/README.md' must exist");
    }

    [TestMethod]
    public void FileExists_DifferentCasingTracked_Fails()
    {
        // A folder renamed in the file system to the template casing fails while Git records the old casing.
        using ValidationFixture fixture = new();
        fixture.WriteTemplateFile("docs/README.md");
        fixture.WriteRepositoryFile("Docs/README.md", "# Example");
        fixture.StageRepositoryFiles();
        fixture.RenameRepositoryDirectory("Docs", "docs");

        ValidationAssert.Fails(fixture.Validate(ProjectName), "File 'docs/README.md' must exist, but a path differing only in case was found.");
    }

    [TestMethod]
    public void Directory_DifferentCasing_Fails()
    {
        // A folder that differs in case from the template folder fails.
        using ValidationFixture fixture = new();
        fixture.WriteTemplateFile("docs/README.md");
        fixture.WriteRepositoryFile("Docs/README.md", "# Example");

        ValidationAssert.FailsStartingWith(fixture.Validate(ProjectName), "Directory 'docs' not found");
    }

    [TestMethod]
    public void Directory_MissingDirectory_Fails()
    {
        // A template folder missing from the repository is reported as missing.
        using ValidationFixture fixture = new();
        fixture.WriteTemplateFile("docs/README.md");

        ValidationAssert.Fails(fixture.Validate(ProjectName), "Directory 'docs' not found.");
    }

    [TestMethod]
    public void MustNotExist_PresentFile_Fails()
    {
        // A file listed in .prefect-must-not-exist fails when the repository contains it.
        using ValidationFixture fixture = new();
        fixture.WriteTemplateFile(".prefect-must-not-exist", "README.md");
        fixture.WriteRepositoryFile("README.md", "# Example");

        ValidationAssert.Fails(fixture.Validate(ProjectName), "File 'README.md' must not exist.");
    }

    [TestMethod]
    public void InterpolatedFile_ProjectName_MatchesContents()
    {
        // An interpolated file matches once the project name replaces $PROJECT$ in its path and contents.
        using ValidationFixture fixture = new();
        fixture.WriteTemplateFile(".prefect-interpolated-files", "$PROJECT$.yml");
        fixture.WriteTemplateFile("$PROJECT$.yml", "name: $PROJECT$");
        fixture.WriteRepositoryFile("Example.yml", "name: Example");

        ValidationAssert.Passes(fixture.Validate(ProjectName));
    }

    [TestMethod]
    public void InterpolatedFile_DifferentProjectName_Fails()
    {
        // An interpolated file that refers to a different project fails the content check.
        using ValidationFixture fixture = new();
        fixture.WriteTemplateFile(".prefect-interpolated-files", "$PROJECT$.yml");
        fixture.WriteTemplateFile("$PROJECT$.yml", "name: $PROJECT$");
        fixture.WriteRepositoryFile("Example.yml", "name: Other");

        ValidationAssert.Fails(fixture.Validate(ProjectName), "Contents of 'Example.yml' do not match the reference.");
    }

    [TestMethod]
    public void Layers_MissingSecondLayerFile_Fails()
    {
        // The files of every layer are required, not only those of the first layer.
        using ValidationFixture fixture = new();
        fixture.WriteLayerFile("base", "base.json", "{}");
        fixture.WriteLayerFile("extra", "extra.json", "{}");
        fixture.WriteRepositoryFile("base.json", "{}");

        ValidationAssert.Fails(fixture.Validate(["base", "extra"], ProjectName), "File 'extra.json' must exist.");
    }

    [TestMethod]
    public void Layers_SharedDirectory_Passes()
    {
        // A folder present in two layers is required once, with the files of both layers.
        using ValidationFixture fixture = new();
        fixture.WriteLayerFile("base", "docs/base.md", "# Base");
        fixture.WriteLayerFile("extra", "docs/extra.md", "# Extra");
        fixture.WriteRepositoryFile("docs/base.md", "# Base");
        fixture.WriteRepositoryFile("docs/extra.md", "# Extra");

        ValidationAssert.Passes(fixture.Validate(["base", "extra"], ProjectName));
    }

    [TestMethod]
    public void Layers_DuplicateFile_Throws()
    {
        // A file provided by two layers is a template error.
        using ValidationFixture fixture = new();
        fixture.WriteLayerFile("base", "config.json", "{}");
        fixture.WriteLayerFile("extra", "config.json", "[]");

        InvalidOperationException exception = Assert.ThrowsExactly<InvalidOperationException>(
            () => fixture.Validate(["base", "extra"], ProjectName));
        StringAssert.Contains(exception.Message, "both provide 'config.json'");
    }

    [TestMethod]
    public void Layers_ForbiddenRequiredFile_Throws()
    {
        // A path one layer requires and another layer lists in .prefect-must-not-exist is a template error.
        using ValidationFixture fixture = new();
        fixture.WriteLayerFile("base", ".prefect-must-not-exist", "README.md");
        fixture.WriteLayerFile("extra", "README.md", "# Example");

        InvalidOperationException exception = Assert.ThrowsExactly<InvalidOperationException>(
            () => fixture.Validate(["base", "extra"], ProjectName));
        StringAssert.Contains(exception.Message, "forbids 'README.md'");
    }

    [TestMethod]
    public void Layers_CrossLayerIgnoredContent_Fails()
    {
        // The .prefect-ignore-content index of a layer applies only to the files of that layer.
        using ValidationFixture fixture = new();
        fixture.WriteLayerFile("base", ".prefect-ignore-content", "config.json");
        fixture.WriteLayerFile("extra", "config.json", "{}");
        fixture.WriteRepositoryFile("config.json", "[]");

        ValidationAssert.Fails(fixture.Validate(["base", "extra"], ProjectName), "Contents of 'config.json' do not match the reference.");
    }

    [TestMethod]
    public void Layers_DifferentKinds_Throws()
    {
        // Layers that declare a template kind must declare the same one.
        using ValidationFixture fixture = new();
        fixture.WriteLayerFile("base", ".prefect-template-kind", "BonsaiFoundation");
        fixture.WriteLayerFile("extra", ".prefect-template-kind", "HarpTech");

        InvalidOperationException exception = Assert.ThrowsExactly<InvalidOperationException>(
            () => fixture.Validate(["base", "extra"], ProjectName));
        StringAssert.Contains(exception.Message, "different template kinds");
    }
}
