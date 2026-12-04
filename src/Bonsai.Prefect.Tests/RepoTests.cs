using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Bonsai.Prefect.Tests;

[TestClass]
public class RepoTests
{
    [TestMethod]
    public void ProjectName_ShortestSolution_IsSelected()
    {
        // With several solution files, the project name comes from the shortest one.
        using ValidationFixture fixture = new();
        fixture.WriteTemplateFile(".prefect-interpolated-files", "$PROJECT$.yml");
        fixture.WriteTemplateFile("$PROJECT$.yml", "name: $PROJECT$");
        fixture.WriteRepositoryFile("Example.sln");
        fixture.WriteRepositoryFile("Example.Extras.sln");
        fixture.WriteRepositoryFile("Example.yml", "name: Example");

        ValidationAssert.Passes(fixture.Validate());
    }

    [TestMethod]
    public void ProjectName_NoSolution_Fails()
    {
        // A repository without a solution file or an override has no project name.
        using ValidationFixture fixture = new();

        ValidationAssert.Fails(fixture.Validate(), "Could not determine the project name for the repo.");
    }

    [TestMethod]
    public void ProjectName_Override_IsSelected()
    {
        // A project name specified on the command line takes precedence over the solution files.
        using ValidationFixture fixture = new();
        fixture.WriteTemplateFile(".prefect-interpolated-files", "$PROJECT$.yml");
        fixture.WriteTemplateFile("$PROJECT$.yml", "name: $PROJECT$");
        fixture.WriteRepositoryFile("Other.sln");
        fixture.WriteRepositoryFile("Example.yml", "name: Example");

        ValidationAssert.Passes(fixture.Validate("Example"));
    }
}
