using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LibGit2Sharp;

namespace Bonsai.Prefect;

//TODO: Redo this using libgit2 now that we have it as a dependency
// With it we should also be able to automatically update submodules to use the appropriate revision
// Unfortunately LibGit2Sharp does not expose the functionality required to add new submodules, so
// we won't be able to do that for fresh repos.
internal sealed class SubmoduleValidationRule : Rule
{
    private const string DocfxToolsRevision = "06caa6a6aa94df3caeead0a12fe11b676870f5b0";

    public override string Description => $"Verify submodule usage";

    private struct Submodule
    {
        public string Name;
        public string Path;
        public string Url;
    }

    /// <summary>
    /// Represents a submodule which must be present in the .gitmodules, with the oldest revision it
    /// may record.
    /// </summary>
    private readonly record struct RequiredSubmodule(string RepoSlug, string RepoPath, string? MinimumRevision);

    private readonly List<RequiredSubmodule> requiredSubmodules;

    /// <summary>
    /// Initializes a new instance of the <see cref="SubmoduleValidationRule"/> class.
    /// </summary>
    /// <param name="docfxToolsRevision">
    /// The oldest revision of the docfx-tools repository that the docs submodule may record.
    /// </param>
    public SubmoduleValidationRule(string docfxToolsRevision = DocfxToolsRevision)
        => requiredSubmodules = [new("bonsai-rx/docfx-tools", "docs/bonsai-docfx", docfxToolsRevision)];

    /// <summary>
    /// List of repo slugs which must not be present in the .gitmodules
    /// </summary>
    private List<string> forbiddenSubmodules =
    [
        // Legacy docfx assets repo
        "bonsai-rx/docfx-assets",
    ];

    public override string? Validate(Repo repo)
    {
        string relativePath = ".gitmodules";
        string gitmodulesPath = Path.Combine(repo.RootPath, relativePath);

        StringBuilder errors = new();

        // Read in submodules
        // Probably not the most robust parsing, but it'll get the job done
        // (This file is almost always manipulated via Git and not directly, so it should be consistent.)
        List<Submodule> submodules = new();
        if (File.Exists(gitmodulesPath))
        {
            int lineNumber = 0;
            string? name = null;
            string? path = null;
            string? url = null;
            foreach (string _line in File.ReadAllLines(gitmodulesPath).Concat([""])) // Concat assures we always run an extra loop to take care of the final section
            {
                lineNumber++;
                ReadOnlySpan<char> line = _line.AsSpan().Trim();

                // Check if we finished a section on the previous line
                if (name is not null && path is not null && url is not null)
                {
                    submodules.Add(new Submodule()
                    {
                        Name = name,
                        Path = path,
                        Url = url,
                    });
                    name = path = url = null;
                }


                // New section
                const string sectionStartPrefix = "[submodule \"";
                const string sectionEndSuffix = "\"]";
                if (line.StartsWith(sectionStartPrefix) && line.EndsWith(sectionEndSuffix))
                {
                    if (name is not null || path is not null || url is not null)
                        errors.AppendLine($"{relativePath}:{lineNumber} starts a new submodule but we didn't finish parsing the last one!");
                    name = line.Slice(sectionStartPrefix.Length, line.Length - sectionStartPrefix.Length - sectionEndSuffix.Length).ToString();
                    path = url = null;
                    continue;
                }

                // Path parameter
                const string pathPrefix = "path = ";
                if (line.StartsWith(pathPrefix))
                {
                    path = line.Slice(pathPrefix.Length).ToString();
                    continue;
                }

                // URL parameter
                const string urlPrefix = "url = ";
                if (line.StartsWith(urlPrefix))
                {
                    line = line.Slice(urlPrefix.Length).ToString();

                    // Don't allow SSH or off-platform submodules
                    if (!line.StartsWith("https://github.com/"))
                        errors.AppendLine($"{relativePath}:{lineNumber} '{line}' is not an HTTPS GitHub URL");

                    const string gitSuffix = ".git";
                    if (line.EndsWith(gitSuffix))
                        line = line.Slice(0, line.Length - gitSuffix.Length);
                    if (line.EndsWith("/"))
                        line = line.Slice(0, line.Length - 1);

                    url = line.ToString().ToLowerInvariant();
                    continue;
                }

                // Skip blanks
                if (line.Length == 0)
                    continue;

                // Ignore the branch setting
                if (line.StartsWith("branch = "))
                    continue;

                // If we got this far we don't know what to do with this line
                // There are other options that can appear in the .gitmodules file, but they aren't common so we
                // don't tolerate them for now
                errors.AppendLine($"Not sure how to parse '{line}' from '{relativePath}' @ line {lineNumber}");
            }

            if (name is not null || path is not null || url is not null)
                errors.AppendLine($"Finished reading submodules file but we never finished parsing the last entry!");
        }

        // Validate submodules
        HashSet<string> missingSubmodules = new(requiredSubmodules.Select(s => s.RepoSlug));

        foreach (Submodule submodule in submodules)
        {
            // Check if this submodule is forbidden
            bool isForbidden = forbiddenSubmodules.Any(forbidden => submodule.Url.Contains(forbidden));
            if (isForbidden)
            {
                errors.AppendLine($"Git submodule '{submodule.Name}' at '{submodule.Path}' is not permitted.");
                break;
            }

            // Check if this submodule is required
            foreach (RequiredSubmodule required in requiredSubmodules)
            {
                if (!submodule.Url.Contains(required.RepoSlug))
                    continue;

                missingSubmodules.Remove(required.RepoSlug);

                // Validate location
                if (submodule.Path != required.RepoPath)
                    errors.AppendLine($"Git submodule '{submodule.Name}' at '{submodule.Path}' is expected to be at '{required.RepoPath}'");

                // Validate revision
                if (required.MinimumRevision is not null)
                    ValidateRevision(submodule, required.MinimumRevision);

                break;
            }
        }

        // Complain about all missing required submodules
        foreach (string repoSlug in missingSubmodules)
        {
            RequiredSubmodule required = requiredSubmodules.First(s => s.RepoSlug == repoSlug);

            errors.Append($"Expected to find submodule at '{required.RepoPath}' pointed to {repoSlug}");
            if (required.MinimumRevision is not null)
                errors.Append($" at or after {required.MinimumRevision}");
            errors.AppendLine();
        }

        return errors.Length > 0 ? errors.ToString() : null;

        void ValidateRevision(Submodule submodule, string minimumRevision)
        {
            string? recordedRevision = repo.Git.Submodules[submodule.Name]?.IndexCommitId?.Sha;
            if (recordedRevision is null)
            {
                errors.AppendLine($"Git submodule '{submodule.Name}' @ '{submodule.Path}' has no revision recorded in the repository.");
                return;
            }

            string submodulePath = Path.Combine(repo.RootPath, submodule.Path);
            if (!Repository.IsValid(submodulePath))
            {
                errors.AppendLine(
                    $"Git submodule '{submodule.Name}' @ '{submodule.Path}' does not appear to be checked out. " +
                    "Ensure submodules are up-to-date.");
                return;
            }

            using Repository submoduleGit = new(submodulePath);
            Commit? recordedCommit = submoduleGit.Lookup<Commit>(recordedRevision);
            Commit? minimumCommit = submoduleGit.Lookup<Commit>(minimumRevision);
            if (recordedCommit is null || minimumCommit is null)
            {
                errors.AppendLine(
                    $"Git submodule '{submodule.Name}' @ '{submodule.Path}' does not contain the history needed " +
                    $"to compare Git revision '{recordedRevision}' with the required '{minimumRevision}'. " +
                    "Ensure the full submodule history is fetched.");
                return;
            }

            if (submoduleGit.ObjectDatabase.FindMergeBase(recordedCommit, minimumCommit)?.Id != minimumCommit.Id)
            {
                errors.AppendLine(
                    $"Git submodule '{submodule.Name}' points to Git revision '{recordedRevision}', " +
                    $"which does not include the required '{minimumRevision}'. " +
                    "The submodule is likely out-of-date.");
            }
        }
    }
}

