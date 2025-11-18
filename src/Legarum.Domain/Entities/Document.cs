using Legarum.Domain.Enums;

namespace Legarum.Domain.Entities;

public class Document
{
    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public string? Description { get; private set; }
    public string FileName { get; private set; }
    public string FileType { get; private set; }
    public long FileSizeBytes { get; private set; }
    public string StoragePath { get; private set; }
    public DocumentStatus Status { get; private set; }
    public DateTime UploadedAt { get; private set; }
    public DateTime? AnalyzedAt { get; private set; }
    public Guid? UserId { get; private set; }
    
    // Navigation properties
    public List<DocumentVersion> Versions { get; private set; }
    public DocumentAnalysis? Analysis { get; private set; }

    protected Document() 
    { 
        // For EF Core
        Versions = new List<DocumentVersion>();
    }

    public Document(string title, string fileName, string fileType, long fileSizeBytes, string storagePath, string? description = null, Guid? userId = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Document title is required", nameof(title));
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name is required", nameof(fileName));
        if (fileSizeBytes <= 0)
            throw new ArgumentException("File size must be greater than zero", nameof(fileSizeBytes));

        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        FileName = fileName;
        FileType = fileType;
        FileSizeBytes = fileSizeBytes;
        StoragePath = storagePath;
        Status = DocumentStatus.Uploaded;
        UploadedAt = DateTime.UtcNow;
        UserId = userId;
        Versions = new List<DocumentVersion>();
    }

    public void UpdateStatus(DocumentStatus newStatus)
    {
        Status = newStatus;
        
        if (newStatus == DocumentStatus.Analyzed)
        {
            AnalyzedAt = DateTime.UtcNow;
        }
    }

    public void SetAnalysis(DocumentAnalysis analysis)
    {
        Analysis = analysis ?? throw new ArgumentNullException(nameof(analysis));
        UpdateStatus(DocumentStatus.Analyzed);
    }
}