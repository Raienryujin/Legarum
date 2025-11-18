namespace Legarum.Domain.Entities;

public class DocumentVersion
{
    public Guid Id { get; private set; }
    public Guid DocumentId { get; private set; }
    public int VersionNumber { get; private set; }
    public string FileName { get; private set; }
    public string StoragePath { get; private set; }
    public long FileSizeBytes { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public string? ChangeNotes { get; private set; }
    
    // Navigation
    public Document Document { get; private set; } = null!;

    protected DocumentVersion() { }

    public DocumentVersion(Guid documentId, int versionNumber, string fileName, string storagePath, long fileSizeBytes, string? changeNotes = null)
    {
        if (versionNumber <= 0)
            throw new ArgumentException("Version number must be positive", nameof(versionNumber));
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name is required", nameof(fileName));
        if (fileSizeBytes <= 0)
            throw new ArgumentException("File size must be greater than zero", nameof(fileSizeBytes));

        Id = Guid.NewGuid();
        DocumentId = documentId;
        VersionNumber = versionNumber;
        FileName = fileName;
        StoragePath = storagePath;
        FileSizeBytes = fileSizeBytes;
        ChangeNotes = changeNotes;
        CreatedAt = DateTime.UtcNow;
    }
}