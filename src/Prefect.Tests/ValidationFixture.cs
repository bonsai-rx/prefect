using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LibGit2Sharp;

namespace Prefect.Tests;

internal sealed class ValidationFixture : IDisposable
{
    private readonly string rootPath;

    public string TemplatePath { get; }

    public string RepositoryPath { get; }

    public ValidationFixture()
    {
        rootPath = Path.Combine(Path.GetTempPath(), "prefect-tests", Guid.NewGuid().ToString("N"));
        TemplatePath = Path.Combine(rootPath, "template");
        RepositoryPath = Path.Combine(rootPath, "repository");
        Directory.CreateDirectory(TemplatePath);
        Repository.Init(RepositoryPath);
    }

    public void WriteTemplateFile(string relativePath, string contents = "")
        => WriteFile(TemplatePath, relativePath, contents);

    public void WriteRepositoryFile(string relativePath, string contents = "")
        => WriteFile(RepositoryPath, relativePath, contents);

    public void CreateRepositoryDirectory(string relativePath)
        => Directory.CreateDirectory(Path.Combine(RepositoryPath, relativePath));

    public void StageRepositoryFiles()
    {
        using Repository repository = new(RepositoryPath);
        Commands.Stage(repository, "*");
    }

    public void RenameRepositoryDirectory(string relativePath, string newName)
    {
        string sourcePath = Path.Combine(RepositoryPath, relativePath);
        string temporaryPath = sourcePath + ".rename";
        string targetPath = Path.Combine(Path.GetDirectoryName(sourcePath)!, newName);
        Directory.Move(sourcePath, temporaryPath);
        Directory.Move(temporaryPath, targetPath);
    }

    public IReadOnlyList<string> Validate(string? projectName = null)
    {
        Ruleset rules = new(TemplatePath);
        Repo repo = new(RepositoryPath, rules.Kind, projectName);
        try
        {
            return rules.Rules
                .Where(rule => !rules.ShouldSkip(rule, repo))
                .Select(rule => rule.Validate(repo))
                .OfType<string>()
                .ToList();
        }
        finally
        {
            repo.Git.Dispose();
        }
    }

    public string? Validate(Rule rule, string? projectName = null)
    {
        Repo repo = new(RepositoryPath, TemplateKind.None, projectName);
        try
        {
            return rule.Validate(repo);
        }
        finally
        {
            repo.Git.Dispose();
        }
    }

    public void Dispose()
    {
        try
        {
            foreach (string filePath in Directory.EnumerateFiles(rootPath, "*", SearchOption.AllDirectories))
                File.SetAttributes(filePath, FileAttributes.Normal);

            Directory.Delete(rootPath, recursive: true);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private static void WriteFile(string basePath, string relativePath, string contents)
    {
        string fullPath = Path.Combine(basePath, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        File.WriteAllText(fullPath, contents);
    }
}
