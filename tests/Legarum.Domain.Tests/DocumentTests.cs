using Legarum.Domain.Entities;
using Legarum.Domain.Enums;

namespace Legarum.Domain.Tests;

public class DocumentTests
{
    [Fact]
    public void Document_Creation_Should_Set_Properties_Correctly()
    {
        // Arrange & Act
        var document = new Document(
            title: "Test Contract",
            fileName: "contract.pdf",
            fileType: "application/pdf",
            fileSizeBytes: 1024,
            storagePath: "/storage/test.pdf",
            description: "Test description"
        );

        // Assert
        Assert.Equal("Test Contract", document.Title);
        Assert.Equal("contract.pdf", document.FileName);
        Assert.Equal(DocumentStatus.Uploaded, document.Status);
        Assert.NotEqual(Guid.Empty, document.Id);
    }

    [Fact]
    public void Document_Should_Require_Title()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Document("", "file.pdf", "application/pdf", 1024, "/path"));
    }

    [Fact]
    public void RiskItem_Should_Calculate_Severity_Correctly()
    {
        // Arrange
        var analysisId = Guid.NewGuid();

        // Act
        var risk = new RiskItem(
            analysisId,
            RiskType.DataSharing,
            RiskSeverity.High,
            "Data Sharing Risk",
            "Your data may be shared with third parties"
        );

        // Assert
        Assert.Equal(RiskSeverity.High, risk.Severity);
        Assert.Equal(RiskType.DataSharing, risk.Type);
    }
}