using Legarum.Application.Interfaces;
using System.Text;

namespace Legarum.Infrastructure.Services;

public class StubTextExtractionService : ITextExtractionService
{
    private readonly IDocumentStorage _documentStorage;
    
    // Supported file types for real extraction
    private readonly HashSet<string> _supportedTextTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "text/plain",
        ".txt",
        "text/csv",
        ".csv"
    };

    // File types we'll support later with proper libraries
    private readonly HashSet<string> _stubbedTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "application/pdf",
        ".pdf",
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        ".docx",
        "application/msword",
        ".doc"
    };

    public StubTextExtractionService(IDocumentStorage documentStorage)
    {
        _documentStorage = documentStorage;
    }

    public async Task<string> ExtractTextAsync(Stream fileStream, string fileType, CancellationToken cancellationToken = default)
    {
        // Handle text files - actually read them
        if (_supportedTextTypes.Contains(fileType.ToLower()))
        {
            using var reader = new StreamReader(fileStream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, leaveOpen: true);
            return await reader.ReadToEndAsync(cancellationToken);
        }

        // Handle stubbed types - return sample text
        if (_stubbedTypes.Contains(fileType.ToLower()))
        {
            return GenerateStubText(fileType);
        }

        throw new NotSupportedException($"File type '{fileType}' is not supported for text extraction.");
    }

    public async Task<string> ExtractTextFromPathAsync(string filePath, string fileType, CancellationToken cancellationToken = default)
    {
        using var stream = await _documentStorage.GetFileAsync(filePath, cancellationToken);
        return await ExtractTextAsync(stream, fileType, cancellationToken);
    }

    public bool IsFileTypeSupported(string fileType)
    {
        return _supportedTextTypes.Contains(fileType.ToLower()) || 
               _stubbedTypes.Contains(fileType.ToLower());
    }

    private string GenerateStubText(string fileType)
    {
        var isWord = fileType.Contains("word") || fileType.Contains("docx") || fileType.Contains("doc");
        var documentType = isWord ? "Word document" : "PDF";

        return $@"[STUB TEXT - Real extraction for {documentType} will be implemented later]

TERMS OF SERVICE AGREEMENT

Last Updated: January 1, 2024

1. ACCEPTANCE OF TERMS
By accessing or using our services, you agree to be bound by these Terms of Service and all applicable laws and regulations. If you do not agree with any of these terms, you are prohibited from using or accessing this service.

2. USE LICENSE
Permission is granted to temporarily download one copy of the materials for personal, non-commercial transitory viewing only. This license shall automatically terminate if you violate any of these restrictions.

3. DATA COLLECTION AND PRIVACY
We collect and process personal data as described in our Privacy Policy. By using our services, you consent to:
- Collection of usage data and analytics
- Sharing data with third-party service providers
- Use of cookies and tracking technologies
- Transfer of data to servers located in various jurisdictions

4. AUTOMATIC RENEWAL
This subscription will automatically renew at the end of each billing period unless cancelled at least 24 hours before the renewal date. Charges will be applied to your payment method on file.

5. LIMITATION OF LIABILITY
In no event shall our company be liable for any damages arising out of the use or inability to use the materials on our service, even if we have been notified of the possibility of such damages.

6. ARBITRATION CLAUSE
Any disputes arising from these terms shall be resolved through binding arbitration in accordance with the rules of the American Arbitration Association. You waive your right to a jury trial.

7. UNILATERAL MODIFICATIONS
We reserve the right to modify these terms at any time without prior notice. Your continued use of the service following any changes indicates your acceptance of the new terms.

8. TERMINATION
We may terminate or suspend your account immediately, without prior notice or liability, for any reason whatsoever, including without limitation if you breach the Terms.

9. INDEMNIFICATION
You agree to defend, indemnify, and hold harmless our company from any claim or demand made by any third party due to or arising out of your breach of these Terms.

10. GOVERNING LAW
These terms shall be governed and construed in accordance with the laws of Delaware, without regard to its conflict of law provisions.";
    }
}