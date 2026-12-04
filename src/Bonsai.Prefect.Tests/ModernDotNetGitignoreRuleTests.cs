using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Bonsai.Prefect.Tests;

[TestClass]
public class ModernDotNetGitignoreRuleTests
{
    const string RequiredPatterns = """
        .vs/
        *.user
        /artifacts/
        **/.bonsai/Settings/
        **/.bonsai/Packages/
        **/.bonsai/Bonsai.exe*
        """;

    [TestMethod]
    public void Validate_RequiredPatterns_Passes()
    {
        // A .gitignore holding every required pattern passes.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile(".gitignore", RequiredPatterns);

        ValidationAssert.Passes(fixture.Validate(new ModernDotNetGitignoreRule()));
    }

    [TestMethod]
    public void Validate_ExtraPatterns_Passes()
    {
        // Patterns beyond the required set are allowed.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile(".gitignore", RequiredPatterns + "\n__pycache__/");

        ValidationAssert.Passes(fixture.Validate(new ModernDotNetGitignoreRule()));
    }

    [TestMethod]
    public void Validate_MissingUserPattern_Fails()
    {
        // A .gitignore without the *.user pattern fails.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile(".gitignore", RequiredPatterns.Replace("*.user", ""));

        ValidationAssert.FailsWith(fixture.Validate(new ModernDotNetGitignoreRule()), "Pattern '*.user' was expected but not found.");
    }

    [TestMethod]
    public void Validate_LegacyPattern_Fails()
    {
        // A legacy pattern such as bin is reported for removal.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile(".gitignore", RequiredPatterns + "\nbin");

        ValidationAssert.FailsWith(fixture.Validate(new ModernDotNetGitignoreRule()), "Pattern 'bin' is legacy and should be removed.");
    }

    [TestMethod]
    public void Validate_MissingFile_Fails()
    {
        // A repository without a .gitignore fails.
        using ValidationFixture fixture = new();

        ValidationAssert.FailsWith(fixture.Validate(new ModernDotNetGitignoreRule()), "File '.gitignore' must exist.");
    }
}
