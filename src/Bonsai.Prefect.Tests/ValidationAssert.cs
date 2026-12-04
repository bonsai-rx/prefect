using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Bonsai.Prefect.Tests;

internal static class ValidationAssert
{
    public static void Passes(IReadOnlyList<string> failures)
        => Assert.AreEqual(0, failures.Count, $"Unexpected failures:{Environment.NewLine}{string.Join(Environment.NewLine, failures)}");

    public static void Passes(string? failure)
        => Assert.IsNull(failure, $"Unexpected failure:{Environment.NewLine}{failure}");

    public static void Fails(IReadOnlyList<string> failures, string expectedFailure)
        => Assert.IsTrue(failures.Contains(expectedFailure), $"Expected failure '{expectedFailure}' not found in:{Environment.NewLine}{string.Join(Environment.NewLine, failures)}");

    public static void FailsStartingWith(IReadOnlyList<string> failures, string expectedStart)
        => Assert.IsTrue(failures.Any(
            failure => failure.StartsWith(expectedStart, StringComparison.Ordinal)),
            $"Expected prefix '{expectedStart}' not found in:{Environment.NewLine}{string.Join(Environment.NewLine, failures)}");

    public static void FailsWith(string? failure, string expectedText)
    {
        Assert.IsNotNull(failure, $"Expected a failure containing '{expectedText}'.");
        StringAssert.Contains(failure, expectedText);
    }
}
