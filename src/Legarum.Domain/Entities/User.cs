namespace Legarum.Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; }
    public string Name { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? LastLoginAt { get; private set; }
    
    // Navigation
    public List<Document> Documents { get; private set; }

    protected User() 
    { 
        Documents = new List<Document>();
    }

    public User(string email, string name)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required", nameof(email));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required", nameof(name));

        Id = Guid.NewGuid();
        Email = email;
        Name = name;
        CreatedAt = DateTime.UtcNow;
        Documents = new List<Document>();
    }

    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
    }
}