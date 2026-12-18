# Prefect

Prefect checks a set of repositories against a reference template, so that they share the same build files, CI configuration and documentation layout. It reports where each repository departs from the template, from missing or changed files to project settings, and can fix many of these automatically.

## Installation

Prefect is distributed as the `Bonsai.Prefect` .NET tool, which installs the `bonsai.prefect` command. To run it in the CI of a repository, add it to the tool manifest of that repository:

```
dotnet tool install Bonsai.Prefect
```

To install it for every repository on a machine:

```
dotnet tool install --global Bonsai.Prefect
```

## Usage

Validate a repository against the `bonsai` template:

```
bonsai.prefect path/to/repository --template bonsai
```

When the tool is installed in the tool manifest of a repository, run it from the repository folder:

```
dotnet bonsai.prefect . --template bonsai
```

The repository argument also accepts a folder of repositories, and `--auto-fix` applies the fixes that can be made automatically, which may overwrite or delete files. Run `bonsai.prefect --help` for every argument, the format of the reference templates, and the exit codes.

## Additional Documentation

For additional documentation, refer to the [official Bonsai.Prefect documentation](https://bonsai-rx.org/prefect).

## Feedback & Contributing

`Bonsai.Prefect` is released as open source under the [MIT license](https://licenses.nuget.org/MIT). Bug reports and contributions are welcome at [the GitHub repository](https://github.com/bonsai-rx/prefect).