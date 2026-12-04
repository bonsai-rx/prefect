using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Bonsai.Prefect.Tests;

[TestClass]
public class SolutionStructureRuleTests
{
    const string EmptySolution = """

        Microsoft Visual Studio Solution File, Format Version 12.00
        # Visual Studio Version 17
        VisualStudioVersion = 17.0.31903.59
        MinimumVisualStudioVersion = 10.0.40219.1
        Global
        EndGlobal

        """;

    const string Project = """<Project Sdk="Microsoft.NET.Sdk" />""";

    [TestMethod]
    public void Validate_NestedProject_IsSkipped()
    {
        // A project file inside the folder of another project is template content, not a project of
        // the solution.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile("Example.sln", EmptySolution);
        fixture.WriteRepositoryFile("src/Example/Example.csproj", Project);
        fixture.WriteRepositoryFile("src/Example/content/Template/Template.csproj", Project);

        string? failure = fixture.Validate(new SolutionStructureRule());

        ValidationAssert.FailsWith(failure, "Example.csproj' is not present.");
        Assert.IsFalse(failure!.Contains("Template.csproj"), $"Unexpected nested project in:\n{failure}");
    }
}
