# General rules

These rules apply to every repository, whatever the template. They check that the repository has a project name and matches the files of the template. Template kinds add further rules written in code, such as the [Bonsai Foundation rules](bonsai-foundation-rules.md). Run `dotnet bonsai.prefect --template bonsai` without a repository to list every rule.

## Project name

The repository must have a solution file at its root, which gives the project name, unless the project name option sets it. The project name replaces the `$PROJECT$` variable in the template.

## Template files

These rules are generated from the files of the template, one for each file or folder.

### Files and folders

Every file and folder of the template must exist in the repository at the same path, with the same casing.

### File contents

Each file must match the template in the way its contents require:

- **Empty files** only have to exist, so the repository can fill them as needed.
- **Text files** must have the same contents, compared regardless of line endings.
- **Binary files**, such as the package icon, must be identical byte for byte.
- **Files listed in `.prefect-ignore-content`** only have to exist, whatever their contents.
- **Files listed in `.prefect-interpolated-files`** must match the template after its variables are replaced.

### Files that must not exist

Files listed in `.prefect-must-not-exist` must not be present in the repository.

## Automatic fixes

The automatic fixes add the missing files and folders of the template, and replace the files whose contents differ. A file listed in `.prefect-ignore-content` is written only when it is missing. Files that must not exist are reported for a manual edit, as is a repository without a project name.
