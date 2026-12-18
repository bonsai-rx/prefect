# Getting started

Prefect is the tool the [Bonsai Foundation](https://bonsai-rx.org/foundation/) uses to check that its repositories follow a common layout, in which every package shared with the community is built, tested, released, and documented. It reports every place where a repository departs from the layout, and its automatic fixes bring most of them into line. The Prefect reference templates share this layout openly with anyone who maintains a Bonsai package.

## Why a common layout

Repositories with the same layout can be maintained together. A fix to the build or to the release workflow is made once in the template, and Prefect then brings each repository up to date. A contributor who knows one repository finds the same structure in the next one, and a new package has a tested release process from its first version.

## What Prefect checks

The `bonsai` template describes a repository that contains one or more Bonsai packages. For each repository, Prefect checks the following:

- **Files.** Every file of the template exists, and the files whose contents the template specifies, such as the shared build files and the GitHub Actions workflow, have the same contents.
- **Projects.** Project files target only permitted frameworks, and leave package metadata to the shared build files.
- **Configuration.** The license and the patterns in `.gitignore` follow the template, and the documentation tools are at least the version it requires.

The checks currently follow the conventions of the Bonsai Foundation, including its license and copyright notice.

## Running Prefect

Prefect is distributed as the `Bonsai.Prefect` .NET tool. Install it in the tool manifest of a repository, and run it from the repository folder:

```powershell
dotnet tool install Bonsai.Prefect
dotnet bonsai.prefect . --template bonsai
```

The report lists each difference from the template. Run `dotnet bonsai.prefect --help` for every argument and the format of the reference templates.

To bring a package created from the [Bonsai templates](xref:create-package) into the common layout, see [From template to Prefect](articles/template-to-prefect.md).
