# Reference templates

A reference template is a folder that describes how a repository should be laid out. Prefect compares a repository with the template file by file, and reports every file that is missing, different, or not allowed. Prefect currently includes one template, `bonsai`, for repositories that contain Bonsai packages.

## Why a common layout

Repositories with the same layout can be maintained together. A fix to the build or to the release workflow is made once in the template, and Prefect then brings each repository up to date. A contributor who knows one repository finds the same structure in the next one, and a new package has a tested release process from its first version.

## Files and folders

Every file and folder of the template must exist in the repository, and each file must match the template. The [general rules](general-rules.md) describe how each file is compared.

## Configuration files

Files whose names start with `.prefect-` configure the template, and are not required in the repository:

- **`.prefect-ignore-content`** lists files that may differ from the template. The template version is used only when the file is missing, for example by the automatic fixes.
- **`.prefect-interpolated-files`** lists files whose contents contain variables.
- **`.prefect-must-not-exist`** lists files that must not exist in the repository, usually files left over from older layouts.
- **`.prefect-template-kind`** declares a template kind, which adds rules written in code, such as the [Bonsai Foundation rules](bonsai-foundation-rules.md). The `bonsai` template declares the `BonsaiFoundation` kind.

The format of these files is described in the tool help. Run `dotnet bonsai.prefect --help` for the details.

## Variables

File names, and the contents of the files listed in `.prefect-interpolated-files`, can contain two variables:

- **`$PROJECT$`** is the project name, taken from the solution file with the shortest name at the root of the repository, unless it is set with the project name option.
- **`$REPO-SLUG$`** is the name of the folder that contains the repository.

For example, the template file `.github/workflows/$PROJECT$.yml` becomes `.github/workflows/Bonsai.Mixer.yml` in a repository whose solution is `Bonsai.Mixer.sln`. The repository slug also appears in the website address of the package, so clone the repository into a folder with the same name as the repository on GitHub.

## Layers

Several templates can be combined as layers, by listing them after a single template option. The files of all the layers are checked together. A file provided by two layers is an error, as is a path required by one layer and listed in `.prefect-must-not-exist` by another. The configuration files of a layer apply only to the files of that layer, other than the template kind, which must be the same in every layer with a `.prefect-template-kind` file.
