using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Bonsai.Prefect.Tests;

[TestClass]
public class CSharpProjectValidationRuleTests
{
    static string Project(string targetFrameworks) => $"""
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <TargetFrameworks>{targetFrameworks}</TargetFrameworks>
          </PropertyGroup>
        </Project>
        """;

    static string Tool(string targetFramework) => $"""
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>{targetFramework}</TargetFramework>
            <PackAsTool>true</PackAsTool>
          </PropertyGroup>
        </Project>
        """;

    [TestMethod]
    public void Validate_LibraryPermittedFrameworks_Passes()
    {
        // A library targeting only permitted frameworks passes.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile("src/Example/Example.csproj", Project("net472;net8.0"));

        ValidationAssert.Passes(fixture.Validate(new CSharpProjectValidationRule()));
    }

    [TestMethod]
    public void Validate_LibraryUnpermittedFramework_Fails()
    {
        // A library targeting a framework outside the allowlist fails.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile("src/Example/Example.csproj", Project("net472;net9.0"));

        ValidationAssert.FailsWith(fixture.Validate(new CSharpProjectValidationRule()), "Target framework 'net9.0' is not permitted.");
    }

    [TestMethod]
    public void Validate_TestProjectLibraryOnlyFramework_Fails()
    {
        // A test project fails on a framework permitted for libraries but not for tests.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile("src/Example.Tests/Example.Tests.csproj", Project("net48"));

        ValidationAssert.FailsWith(fixture.Validate(new CSharpProjectValidationRule()), "Target framework 'net48' is not permitted for tests.");
    }

    [TestMethod]
    public void Validate_LibraryNet10_Passes()
    {
        // A library may target .NET 10 alongside .NET 8.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile("src/Example/Example.csproj", Project("net8.0;net10.0"));

        ValidationAssert.Passes(fixture.Validate(new CSharpProjectValidationRule()));
    }

    [TestMethod]
    public void Validate_TestProjectNet10_Passes()
    {
        // A test project runs on .NET Framework and on .NET 10.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile("src/Example.Tests/Example.Tests.csproj", Project("net472;net10.0"));

        ValidationAssert.Passes(fixture.Validate(new CSharpProjectValidationRule()));
    }

    [TestMethod]
    public void Validate_TestProjectNet8_Fails()
    {
        // A test project fails on .NET 8, which is permitted for libraries only.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile("src/Example.Tests/Example.Tests.csproj", Project("net8.0"));

        ValidationAssert.FailsWith(fixture.Validate(new CSharpProjectValidationRule()), "Target framework 'net8.0' is not permitted for tests.");
    }

    [TestMethod]
    public void Validate_ToolNet10_Passes()
    {
        // A .NET tool targets .NET 10.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile("src/Example.Tool/Example.Tool.csproj", Tool("net10.0"));

        ValidationAssert.Passes(fixture.Validate(new CSharpProjectValidationRule()));
    }

    [TestMethod]
    public void Validate_ToolNet8_Fails()
    {
        // A .NET tool fails on .NET 8, which is permitted for libraries only.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile("src/Example.Tool/Example.Tool.csproj", Tool("net8.0"));

        ValidationAssert.FailsWith(fixture.Validate(new CSharpProjectValidationRule()), "Target framework 'net8.0' is not permitted for tools.");
    }

    [TestMethod]
    public void Validate_ForbiddenProperty_Fails()
    {
        // A project setting a property reserved for the shared build files fails.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile("src/Example/Example.csproj", """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net8.0</TargetFramework>
                <LangVersion>latest</LangVersion>
              </PropertyGroup>
            </Project>
            """);

        ValidationAssert.FailsWith(fixture.Validate(new CSharpProjectValidationRule()), "Forbidden property 'LangVersion'");
    }

    [TestMethod]
    public void Validate_ForbiddenProperties_KeepDeclarationOrder()
    {
        // Forbidden properties are reported in the order the rule declares them, whatever their order in the project.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile("src/Example/Example.csproj", """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net8.0</TargetFramework>
                <RootNamespace>Example</RootNamespace>
                <Version>1.0.0</Version>
                <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
                <PackageOutputPath>packages</PackageOutputPath>
                <Configuration>Release</Configuration>
                <IsPackable>true</IsPackable>
              </PropertyGroup>
            </Project>
            """);

        string[] expectedFailures =
        [
            "    Forbidden property 'IsPackable'",
            "    Forbidden property 'Configuration'",
            "    Forbidden property 'PackageOutputPath'",
            "    Forbidden property 'AllowUnsafeBlocks'",
            "    Forbidden property 'Version'",
            "    Forbidden property 'RootNamespace'",
        ];
        ValidationAssert.FailsWith(fixture.Validate(new CSharpProjectValidationRule()), string.Join(Environment.NewLine, expectedFailures));
    }

    [TestMethod]
    public void Validate_NestedProject_IsSkipped()
    {
        // A project file inside the folder of another project is template content and is not validated.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile("src/Example/Example.csproj", Project("net472"));
        fixture.WriteRepositoryFile("src/Example/content/Template/Template.csproj", Project("net9.0"));

        ValidationAssert.Passes(fixture.Validate(new CSharpProjectValidationRule()));
    }

    [TestMethod]
    public void Validate_CDataSection_Passes()
    {
        // A project with a CDATA section is validated like any other project.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile("src/Example/Example.csproj", """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net8.0</TargetFramework>
                <Description><![CDATA[Reads & writes]]></Description>
              </PropertyGroup>
            </Project>
            """);

        ValidationAssert.Passes(fixture.Validate(new CSharpProjectValidationRule()));
    }

    [TestMethod]
    public void Validate_MissingFramework_Fails()
    {
        // A project without a target framework fails.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile("src/Example/Example.csproj", """<Project Sdk="Microsoft.NET.Sdk" />""");

        ValidationAssert.FailsWith(fixture.Validate(new CSharpProjectValidationRule()), "Projects must specify target framework(s).");
    }
}
