using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Bonsai.Prefect.Tests;

[TestClass]
public class SubmoduleValidationRuleTests
{
    const string DocfxToolsPath = "docs/bonsai-docfx";
    const string DocfxToolsUrl = "https://github.com/bonsai-rx/docfx-tools";
    const string UnknownRevision = "0123456789abcdef0123456789abcdef01234567";

    [TestMethod]
    public void Validate_MinimumRevision_Passes()
    {
        // A submodule recording exactly the minimum revision passes.
        using ValidationFixture fixture = new();
        fixture.AddRepositorySubmodule(DocfxToolsPath, DocfxToolsUrl);
        string minimum = fixture.CreateSubmoduleCommit(DocfxToolsPath);
        fixture.CheckOutSubmodule(DocfxToolsPath, minimum);
        fixture.StageRepositorySubmodule(DocfxToolsPath);

        ValidationAssert.Passes(fixture.Validate(new SubmoduleValidationRule(minimum)));
    }

    [TestMethod]
    public void Validate_LaterRevision_Passes()
    {
        // A submodule recording a descendant of the minimum revision passes.
        using ValidationFixture fixture = new();
        fixture.AddRepositorySubmodule(DocfxToolsPath, DocfxToolsUrl);
        string minimum = fixture.CreateSubmoduleCommit(DocfxToolsPath);
        string later = fixture.CreateSubmoduleCommit(DocfxToolsPath, minimum);
        fixture.CheckOutSubmodule(DocfxToolsPath, later);
        fixture.StageRepositorySubmodule(DocfxToolsPath);

        ValidationAssert.Passes(fixture.Validate(new SubmoduleValidationRule(minimum)));
    }

    [TestMethod]
    public void Validate_EarlierRevision_Fails()
    {
        // A submodule recording an ancestor of the minimum revision fails.
        using ValidationFixture fixture = new();
        fixture.AddRepositorySubmodule(DocfxToolsPath, DocfxToolsUrl);
        string earlier = fixture.CreateSubmoduleCommit(DocfxToolsPath);
        string minimum = fixture.CreateSubmoduleCommit(DocfxToolsPath, earlier);
        fixture.CheckOutSubmodule(DocfxToolsPath, earlier);
        fixture.StageRepositorySubmodule(DocfxToolsPath);

        ValidationAssert.FailsWith(
            fixture.Validate(new SubmoduleValidationRule(minimum)),
            $"points to Git revision '{earlier}', which does not include the required '{minimum}'");
    }

    [TestMethod]
    public void Validate_DivergedRevision_Fails()
    {
        // A submodule recording a revision on another branch from the minimum revision fails.
        using ValidationFixture fixture = new();
        fixture.AddRepositorySubmodule(DocfxToolsPath, DocfxToolsUrl);
        string root = fixture.CreateSubmoduleCommit(DocfxToolsPath);
        string minimum = fixture.CreateSubmoduleCommit(DocfxToolsPath, root);
        string diverged = fixture.CreateSubmoduleCommit(DocfxToolsPath, root);
        fixture.CheckOutSubmodule(DocfxToolsPath, diverged);
        fixture.StageRepositorySubmodule(DocfxToolsPath);

        ValidationAssert.FailsWith(
            fixture.Validate(new SubmoduleValidationRule(minimum)),
            $"points to Git revision '{diverged}', which does not include the required '{minimum}'");
    }

    [TestMethod]
    public void Validate_UnstagedLaterRevision_Fails()
    {
        // The revision recorded in the repository is checked rather than the one checked out.
        using ValidationFixture fixture = new();
        fixture.AddRepositorySubmodule(DocfxToolsPath, DocfxToolsUrl);
        string earlier = fixture.CreateSubmoduleCommit(DocfxToolsPath);
        string minimum = fixture.CreateSubmoduleCommit(DocfxToolsPath, earlier);
        fixture.CheckOutSubmodule(DocfxToolsPath, earlier);
        fixture.StageRepositorySubmodule(DocfxToolsPath);
        fixture.CheckOutSubmodule(DocfxToolsPath, minimum);

        ValidationAssert.FailsWith(
            fixture.Validate(new SubmoduleValidationRule(minimum)),
            $"points to Git revision '{earlier}', which does not include the required '{minimum}'");
    }

    [TestMethod]
    public void Validate_MissingMinimumRevision_Fails()
    {
        // A submodule without the minimum revision in its history fails instead of passing unchecked.
        using ValidationFixture fixture = new();
        fixture.AddRepositorySubmodule(DocfxToolsPath, DocfxToolsUrl);
        string recorded = fixture.CreateSubmoduleCommit(DocfxToolsPath);
        fixture.CheckOutSubmodule(DocfxToolsPath, recorded);
        fixture.StageRepositorySubmodule(DocfxToolsPath);

        ValidationAssert.FailsWith(
            fixture.Validate(new SubmoduleValidationRule(UnknownRevision)),
            $"does not contain the history needed to compare Git revision '{recorded}' with the required '{UnknownRevision}'");
    }
}
