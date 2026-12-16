using System;
using System.IO;
using System.Security.Cryptography;

namespace Bonsai.Prefect;

internal sealed class FileContentRule : FileExistsRule
{
    private const int BinaryCheckLength = 8000;

    private readonly byte[] _ExpectedHash;
    public ReadOnlySpan<byte> ExpectedHash => _ExpectedHash;

    public override bool AllowFixupOverwrite => true;

    public override string Description => $"File '{RelativePath}' has expected contents";

    public FileContentRule(string relativePath, FileInfo referenceFile)
        : base(relativePath, referenceFile)
    {
        _ExpectedHash = HashContents(File.ReadAllBytes(referenceFile.FullName));
    }

    protected override string? Validate(Repo repo, string fullFilePath, string relativeFilePath)
    {
        if (base.Validate(repo, fullFilePath, relativeFilePath) is string failReason)
            return failReason;

        ReadOnlySpan<byte> actualHash = HashContents(File.ReadAllBytes(fullFilePath));
        return actualHash.SequenceEqual(ExpectedHash) ? null : $"Contents of '{relativeFilePath}' do not match the reference.";
    }

    /// <summary>
    /// Computes the hash of the specified file contents, with line endings normalized to LF unless the
    /// contents are binary.
    /// </summary>
    /// <remarks>
    /// Contents with a NUL byte in their first 8000 bytes are treated as binary, following the Git heuristic.
    /// </remarks>
    private static byte[] HashContents(byte[] contents)
    {
        if (contents.AsSpan(0, Math.Min(contents.Length, BinaryCheckLength)).Contains((byte)0))
            return SHA256.HashData(contents);

        int length = 0;
        byte[] normalized = new byte[contents.Length];
        for (int i = 0; i < contents.Length; i++)
        {
            if (contents[i] != '\r' || i + 1 == contents.Length || contents[i + 1] != '\n')
                normalized[length++] = contents[i];
        }

        return SHA256.HashData(normalized.AsSpan(0, length));
    }
}
