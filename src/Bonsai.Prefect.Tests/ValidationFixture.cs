using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LibGit2Sharp;

namespace Bonsai.Prefect.Tests;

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

    public void WriteLayerFile(string layer, string relativePath, string contents = "")
        => WriteFile(GetLayerPath(layer), relativePath, contents);

    public void WriteRepositoryFile(string relativePath, string contents = "")
        => WriteFile(RepositoryPath, relativePath, contents);

    public void HideRepositoryFile(string relativePath)
    {
        string fullPath = Path.Combine(RepositoryPath, relativePath);
        File.SetAttributes(fullPath, File.GetAttributes(fullPath) | FileAttributes.Hidden);
    }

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
        => Validate(new Ruleset([TemplatePath]), projectName);

    public IReadOnlyList<string> Validate(IReadOnlyList<string> layers, string? projectName = null)
        => Validate(new Ruleset(layers.Select(GetLayerPath).ToList()), projectName);

    private IReadOnlyList<string> Validate(Ruleset rules, string? projectName)
    {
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

    private string GetLayerPath(string layer)
        => Path.Combine(rootPath, "layers", layer);

    private static void WriteFile(string basePath, string relativePath, string contents)
    {
        string fullPath = Path.Combine(basePath, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        File.WriteAllText(fullPath, contents);
    }
}
