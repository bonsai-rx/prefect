# Bonsai Foundation rules

The `BonsaiFoundation` template kind, declared by the `bonsai` template, adds these rules to the [general rules](general-rules.md). They check package information, project settings, and the structure of the repository.

## Package information

These rules check the files that identify the package and its license.

### License

License files must have the location and license text the template expects. Other license files must not be present, except for third-party code in submodules or under `src/Externals`. The license is never written by the automatic fixes.

### Package metadata

`build/Package.props` must set the project URL and the copyright notice the template expects, and every package project must have a description.

## Projects

These rules check every project file in the repository.

### Location

Every project file must be in the `src` folder.

### Target frameworks

Libraries must target only `net462`, `net472`, `net48`, `netstandard2.0`, `net8.0`, or `net8.0-windows`, and test projects only `net472`, `net8.0`, or `net8.0-windows`.

### Shared settings

Projects must leave package metadata, output settings, and compiler settings to the shared build files, and must not import other files or embed the license or the icon themselves.

### Build files

Project and build files must not have an XML declaration or legacy attributes.

### Launch settings

Every package project must have the launch profile that starts the editor with the project loaded.

## Repository structure

These rules check the files that organize the repository as a whole.

### Solution

The repository must have a single solution at its root, which must list every project and every file in the `build` folder.

### Ignored files

`.gitignore` must contain the patterns required for .NET projects and Bonsai environments, and none of the patterns that older layouts used.

### Documentation tools

The documentation tools submodule must refer to the repository the template expects, at least at the revision it requires.

### Legacy files

Files from older layouts must not be present, such as `.hgignore` or `NuGet.config` files outside the Bonsai environment, and the only workflow must be the one provided by the template.

## Automatic fixes

The automatic fixes rewrite the launch settings and the patterns in `.gitignore`, and update the solution. The other rules are reported for a manual edit, including the license, the package information, the project settings, and the documentation tools.
