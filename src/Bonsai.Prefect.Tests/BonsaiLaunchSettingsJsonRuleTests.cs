using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Bonsai.Prefect.Tests;

[TestClass]
public class BonsaiLaunchSettingsJsonRuleTests
{
    [TestMethod]
    public void Validate_ToolWithCDataSection_Passes()
    {
        // A tool project needs no launch settings, also when it holds a CDATA section.
        using ValidationFixture fixture = new();
        fixture.WriteRepositoryFile("src/Example/Example.csproj", """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <PackAsTool>true</PackAsTool>
                <Description><![CDATA[Reads & writes]]></Description>
              </PropertyGroup>
            </Project>
            """);

        ValidationAssert.Passes(fixture.Validate(new BonsaiLaunchSettingsJsonRule()));
    }
}
