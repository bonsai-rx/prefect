using System;
using System.CommandLine;
using System.CommandLine.Help;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Bonsai.Prefect.Tests;

[TestClass]
public class ExtendedHelpActionTests
{
    [TestMethod]
    public void Invoke_RedirectedOutput_WritesHelp()
    {
        // Help is written even when the output is redirected.
        RootCommand rootCommand = new("Example command.");
        HelpOption helpOption = rootCommand.Options.OfType<HelpOption>().Single();
        ExtendedHelpAction action = new((HelpAction)helpOption.Action!);
        TextWriter output = Console.Out;
        using StringWriter writer = new();
        Console.SetOut(writer);
        try
        {
            Assert.AreEqual(0, action.Invoke(rootCommand.Parse("--help")));
        }
        finally
        {
            Console.SetOut(output);
        }

        StringAssert.Contains(writer.ToString(), "Reference template:");
    }
}
