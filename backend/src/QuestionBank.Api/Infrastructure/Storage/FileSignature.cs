namespace QuestionBank.Api.Infrastructure.Storage;

/// <summary>
/// BR-01: decide a file's type from its extension AND its first bytes ("magic number"),
/// never from the browser's Content-Type. PDF starts with "%PDF-", PNG with 89 50 4E 47 0D 0A 1A 0A, JPEG with FF D8 FF.
/// </summary>
public static class FileSignature
{
    public static IReadOnlyCollection<string> AllowedExtensions { get; } = [".pdf", ".png", ".jpg", ".jpeg"];

    /// <summary>এই কয়টা byte পড়লেই সব signature যাচাই করা যায়।</summary>
    public const int HeaderLength = 8;

    private static readonly byte[] PdfMagic = "%PDF-"u8.ToArray();
    private static readonly byte[] PngMagic = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly byte[] JpegMagic = [0xFF, 0xD8, 0xFF];

    /// <summary>
    /// extension আর ফাইলের শুরুর byte দুটো মিললেই ঠিক content type ফেরত দেয়।
    /// অনুমোদিত নয়, বা extension ও আসল ধরন না মিললে null।
    /// </summary>
    public static string? Detect(string fileName, ReadOnlySpan<byte> header)
    {
        var extension = Path.GetExtension(fileName)?.ToLowerInvariant();
        if (string.IsNullOrEmpty(extension))
            return null;

        return extension switch
        {
            ".pdf" when header.StartsWith(PdfMagic) => "application/pdf",
            ".png" when header.StartsWith(PngMagic) => "image/png",
            ".jpg" or ".jpeg" when header.StartsWith(JpegMagic) => "image/jpeg",
            _ => null
        };
    }
}
