# From template to Prefect

The [Bonsai templates](xref:create-package) create a minimal working package: a solution with a project, a Bonsai environment for testing, and optionally a documentation website. A package shared with the community also has to be published for the package manager to install, and its documentation website hosted so the editor can open its help pages. Every package needs to go through these steps whenever a new version is released, and they are easy to get wrong.

Prefect is the tool the [Bonsai Foundation](https://bonsai-rx.org/foundation/) uses to check that its repositories follow a common layout, including a [GitHub Actions](https://docs.github.com/actions) workflow for continuous integration and deployment that automates these steps. Every change is built and tested, and every release publishes its packages to [NuGet.org](https://www.nuget.org/) and updates the documentation. The tool shares this layout openly through its reference templates, for anyone who maintains a Bonsai package, and its automatic fixes bring a repository into line with the layout. This article follows a repository created from the templates as it is prepared for sharing with the community.

## Start from a committed repository

Create the package as described in [Create a Package](xref:create-package), including the environment and the documentation website. Prefect checks Git repositories only, so initialize one in the package folder and commit the files created by the templates. The automatic fixes then appear as changes that can be reviewed before they are committed.

## Check the repository

Prefect is distributed as the `Bonsai.Prefect` .NET tool. Install it in the tool manifest of the repository, and run it from the repository folder:

```powershell
dotnet tool install Bonsai.Prefect
dotnet bonsai.prefect . --template bonsai
```

For a repository created from the templates, the report lists the following kinds of differences:

- **Missing files**, such as the workflow under `.github/workflows`, the package icon, and `build/Project.csproj.props`.
- **Files with different contents**, such as the shared build files under `build`, `global.json`, and parts of the documentation website.
- **Package information** that the template cannot provide, such as the license and the project URL.

Run `dotnet bonsai.prefect --help` for every argument and the format of the reference templates.

## Apply the automatic fixes

Run Prefect again with automatic fixes:

```powershell
dotnet bonsai.prefect . --template bonsai --auto-fix
```

A fix writes the template version of a file, which can overwrite local changes. After each round of fixes, Prefect checks the repository again, and the run ends when only the differences that need a manual edit remain.

## Complete the package information

The remaining differences concern the identity of the package, which the template cannot decide:

- **License.** Add a `LICENSE` file at the root of the repository with the MIT license text that Prefect expects.
- **Project URL and copyright.** Set `PackageProjectUrl` and `Copyright` in `build/Package.props` to the values in the report.

These values are the same for every package of the Bonsai Foundation. The copyright notice names the Bonsai Foundation and its contributors, and the project URL points to the documentation website of the repository under `https://bonsai-rx.org`. Once they are set, Prefect reports no differences, and the repository is ready for its first release.

> [!NOTE]
> The checks currently follow the conventions of the Bonsai Foundation, including its license and copyright notice. Extending them to repositories maintained by other organizations is planned, in line with the aim of the Foundation to support contributions from individuals and organizations alike.

## What the layout provides

The files added by Prefect give the package the same infrastructure as every repository that follows the template.

- **Continuous integration.** The workflow builds and tests every push and pull request on Windows and Linux, in debug and release configurations, and packs the packages. It also builds the documentation website, and renders the images of any workflows in it.
- **Releases.** Publishing a release on GitHub pushes the packages to NuGet.org and publishes the documentation website to GitHub Pages. Packages from every other push go to GitHub Packages.
- **Versioning.** Packages built by the workflow take their version from the release tag, while local builds always have the development version `42.42.42-dev0`, so a package built locally cannot be mistaken for a release.
- **Shared build files.** The files under `build` hold the settings common to every package, such as the output folder, the package metadata, and the symbol packages. Settings specific to the repository go in `build/Project.csproj.props`, which Prefect leaves unchanged.

## Prepare the first release

A few settings live outside the repository, on GitHub and NuGet.org. They are made once, by someone with administrative access to the repository and to the package on NuGet.org:

- **NuGet.org.** Create a trusted publishing policy for the package that refers to the repository, the workflow file, and the `public-release` environment. In that environment, set the `NUGET_USER` secret to the NuGet.org user name that created the policy, and the `NUGET_API_URL` variable to the NuGet.org package source.
- **GitHub Pages.** Set the source of GitHub Pages to GitHub Actions. The `documentation-website` environment is created on the first deployment.

A release is then a GitHub release with a version tag, such as `v0.1.0`.

## Keep the repository up to date

The template changes as the shared infrastructure improves. After the tool is updated, Prefect reports the files that differ from the new template, and the automatic fixes bring them up to date.
