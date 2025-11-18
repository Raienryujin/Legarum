using Legarum.Application.Interfaces;
using Legarum.Application.Queries;
using Legarum.Domain.Entities;
using Moq;

namespace Legarum.Application.Tests;

public class GetDocumentHandlerTests
{
    [Fact]
    public async Task GetDocument_Should_Return_Null_When_Document_Not_Found()
    {
        // Arrange
        var mockRepo = new Mock<IDocumentRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Document?)null);
        
        var handler = new GetDocumentHandler(mockRepo.Object);
        var query = new GetDocumentQuery { DocumentId = Guid.NewGuid() };

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetDocument_Should_Return_Document_When_Found()
    {
        // Arrange
        var document = new Document(
            "Test Doc",
            "test.pdf",
            "application/pdf",
            1024,
            "/storage/test.pdf",
            "Test description"
        );

        var mockRepo = new Mock<IDocumentRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(document.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(document);
        
        var handler = new GetDocumentHandler(mockRepo.Object);
        var query = new GetDocumentQuery { DocumentId = document.Id };

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(document.Id, result.Id);
        Assert.Equal(document.Title, result.Title);
    }
}