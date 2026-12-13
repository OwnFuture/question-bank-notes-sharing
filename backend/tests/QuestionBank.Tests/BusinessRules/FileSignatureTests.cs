using QuestionBank.Api.Infrastructure.Storage;

namespace QuestionBank.Tests.BusinessRules;

/// <summary>
/// BR-01: real PDF/PNG/JPEG accepted; an .exe renamed to .pdf rejected;
/// wrong extension rejected; short header rejected.
/// </summary>
public class FileSignatureTests
{
    [Fact]
    public void Detect_ValidPdf_ReturnsPdfContentType()
    {
        // Arrange
        byte[] header = [0x25, 0x50, 0x44, 0x46, 0x2D, 0x31, 0x2E, 0x37];

        // Act
        var result = FileSignature.Detect("sample.pdf", header);

        // Assert
        Assert.Equal("application/pdf", result);
    }

    [Fact]
    public void Detect_ValidPng_ReturnsPngContentType()
    {
        // Arrange
        byte[] header =
        [
            0x89, 0x50, 0x4E, 0x47,
            0x0D, 0x0A, 0x1A, 0x0A
        ];

        // Act
        var result = FileSignature.Detect("sample.png", header);

        // Assert
        Assert.Equal("image/png", result);
    }

    [Theory]
    [InlineData("sample.jpg")]
    [InlineData("sample.jpeg")]
    public void Detect_ValidJpeg_ReturnsJpegContentType(string fileName)
    {
        // Arrange
        byte[] header = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46];

        // Act
        var result = FileSignature.Detect(fileName, header);

        // Assert
        Assert.Equal("image/jpeg", result);
    }

    [Fact]
    public void Detect_ExeRenamedToPdf_ReturnsNull()
    {
        // Arrange
        byte[] exeHeader = [0x4D, 0x5A, 0x90, 0x00, 0x03, 0x00, 0x00, 0x00];

        // Act
        var result = FileSignature.Detect("malicious.pdf", exeHeader);

        // Assert
        Assert.Null(result);
    }

    [Theory]
    [InlineData("sample.exe")]
    [InlineData("sample.txt")]
    [InlineData("sample.docx")]
    public void Detect_UnsupportedExtension_ReturnsNull(string fileName)
    {
        // Arrange
        byte[] pdfHeader = [0x25, 0x50, 0x44, 0x46, 0x2D, 0x31, 0x2E, 0x37];

        // Act
        var result = FileSignature.Detect(fileName, pdfHeader);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Detect_WrongExtensionForSignature_ReturnsNull()
    {
        // Arrange
        byte[] pngHeader =
        [
            0x89, 0x50, 0x4E, 0x47,
            0x0D, 0x0A, 0x1A, 0x0A
        ];

        // Act
        var result = FileSignature.Detect("sample.pdf", pngHeader);

        // Assert
        Assert.Null(result);
    }

    [Theory]
    [InlineData("sample.pdf", new byte[] { 0x25, 0x50, 0x44 })]
    [InlineData("sample.png", new byte[] { 0x89, 0x50, 0x4E })]
    [InlineData("sample.jpg", new byte[] { 0xFF, 0xD8 })]
    public void Detect_ShortHeader_ReturnsNull(string fileName, byte[] header)
    {
        // Act
        var result = FileSignature.Detect(fileName, header);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Detect_EmptyHeader_ReturnsNull()
    {
        // Arrange
        byte[] header = [];

        // Act
        var result = FileSignature.Detect("sample.pdf", header);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Detect_UppercaseExtension_ReturnsCorrectContentType()
    {
        // Arrange
        byte[] header = [0x25, 0x50, 0x44, 0x46, 0x2D, 0x31, 0x2E, 0x37];

        // Act
        var result = FileSignature.Detect("sample.PDF", header);

        // Assert
        Assert.Equal("application/pdf", result);
    }
}
