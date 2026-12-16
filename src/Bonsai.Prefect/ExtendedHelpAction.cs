using System;
using System.CommandLine;
using System.CommandLine.Help;
using System.CommandLine.Invocation;
using System.Linq;

namespace Bonsai.Prefect
{
    internal class ExtendedHelpAction(HelpAction defaultHelp) : SynchronousCommandLineAction
    {
        private static void WriteHelp(string helpText)
        {
            int absoluteLineLength = 80;
            if (!Console.IsOutputRedirected)
            {
                try
                { absoluteLineLength = Math.Max(40, Console.BufferWidth); }
                catch (PlatformNotSupportedException)
                { }
            }

            foreach (string _line in helpText.Split('\n'))
            {
                ReadOnlySpan<char> line = _line.AsSpan().TrimEnd();
                ReadOnlySpan<char> message = line.TrimStart(' ');
                ReadOnlySpan<char> indent = line.Slice(0, line.Length - message.Length);
                int lineLength = absoluteLineLength - indent.Length;

                do
                {
                    ReadOnlySpan<char> messagePart = message;
                    if (messagePart.Length > lineLength)
                    {
                        messagePart = messagePart.Slice(0, lineLength);
                        int wordBoundary = messagePart.LastIndexOf(' ');
                        if (wordBoundary > 0)
                            messagePart = messagePart.Slice(0, wordBoundary);
                    }

                    Console.WriteLine($"{indent}{messagePart}");
                    message = message.Slice(messagePart.Length).TrimStart(' ');
                }
                while (message.Length > 0);
            }
        }

        public override int Invoke(ParseResult parseResult)
        {
            string preHelpText =
                $"""
            ______
           (, /   )         /)
            _/__ / __   _  //  _  _ _/_
            /     / (__(/_/(__(/_(__(__
         ) /             /)
        (_/             (/

        """;

            WriteHelp(preHelpText);
            int result = defaultHelp.Invoke(parseResult);

            string postHelpText =
                $"""
        Reference template:
            One or more templates included with Prefect, specified by name after `--template` and used as the layers of the reference template.
            For each file and directory in the layers, Prefect checks that it exists in the target.
            For files with contents, Prefect also checks that the contents match.
            Each layer may also contain configuration files that control the behavior of Prefect, described below.
            The configuration files of a layer apply only to the files of that layer.

        Template layers:
            A file provided by two layers is an error, as is a path required by one layer and listed in `.prefect-must-not-exist` by another.
            A directory may be present in several layers.
            Layers that declare a template kind must all declare the same one.

        Template configuration files:
            .prefect-template-kind
                Contains a well-known template kind, which adds programmatic rules to the rule set.
                Supported values are: {string.Join(", ", Enum.GetValues<TemplateKind>().Where(x => x != TemplateKind.None).Select(x => x.ToString()))}

            .prefect-ignore-content
                An index of file paths that are permitted to diverge in the target repo.
                The contents of the file in the template are used only if the file does not yet exist in the target.

            .prefect-interpolated-files
                An index of file paths in the template whose contents are interpolated before validation.

            .prefect-must-not-exist
                An index of file paths that must not exist in the target, typically used for legacy files that are no longer desired.

        File index format:
            File indices list one file path per line.
            Indentation and any trailing whitespace are automatically trimmed.
            Blank lines and lines beginning with `#` are ignored.
            Glob syntax is *not* supported.

        Interpolation:
            The names of all files and the contents of files listed in `.prefect-interpolated-files` are interpolated using the $INTERPOLATION$ syntax.

            The following interpolations are supported:
                $PROJECT$: the human-friendly name of a project, typically the package name.
                $REPO-SLUG$: the name of the repository, which is the name of the folder that contains it.

        Project names:
            The project name corresponding to a repository is inferred unless specified using `--project-name`.
            By default, the name of a project is the name of the shortest-named `.sln` file in the root of the repository.

        Exit code:
            Prefect exits with a non-zero code if any repository fails validation, or if the specified set of repositories contains no repository.
        """;

            WriteHelp(postHelpText);
            return result;
        }
    }
}
