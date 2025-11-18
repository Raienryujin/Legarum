using Legarum.Application.Commands;
using Legarum.Application.DTOs;
using Legarum.Application.Queries;
using Microsoft.AspNetCore.Mvc;

namespace Legarum.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IUploadDocumentHandler _uploadHandler;
    private readonly IGetDocumentHandler _getDocumentHandler;
    private readonly IListDocumentsHandler _listDocumentsHandler;
    private readonly ITriggerAnalysisHandler _triggerAnalysisHandler;

    public DocumentsController(
        IUploadDocumentHandler uploadHandler,
        IGetDocumentHandler getDocumentHandler,
        IListDocumentsHandler listDocumentsHandler,
        ITriggerAnalysisHandler triggerAnalysisHandler)
    {
        _uploadHandler = uploadHandler;
        _getDocumentHandler = getDocumentHandler;
        _listDocumentsHandler = listDocumentsHandler;
        _triggerAnalysisHandler = triggerAnalysisHandler;
    }

    [HttpPost]
    public async Task<ActionResult<DocumentDto>> UploadDocument(
        IFormFile file,
        [FromForm] string title,
        [FromForm] string? description,
        CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
            return BadRequest("File is required");

        if (string.IsNullOrWhiteSpace(title))
            return BadRequest("Title is required");

        using var stream = file.OpenReadStream();
        
        var command = new UploadDocumentCommand
        {
            Title = title,
            Description = description,
            FileStream = stream,
            FileName = file.FileName,
            ContentType = file.ContentType,
            FileSizeBytes = file.Length,
            UserId = null // For now, no auth
        };

        try
        {
            var result = await _uploadHandler.HandleAsync(command, cancellationToken);
            return CreatedAtAction(nameof(GetDocument), new { id = result.Id }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DocumentListDto>>> ListDocuments(
        CancellationToken cancellationToken,
        [FromQuery] int? limit = null,
        [FromQuery] int? offset = null)
    {
        var query = new ListDocumentsQuery
        {
            Limit = limit,
            Offset = offset
        };

        var results = await _listDocumentsHandler.HandleAsync(query, cancellationToken);
        return Ok(results);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DocumentDetailDto>> GetDocument(
        Guid id,
        CancellationToken cancellationToken,
        [FromQuery] bool includeAnalysis = false)
    {
        var query = new GetDocumentQuery
        {
            DocumentId = id,
            IncludeAnalysis = includeAnalysis
        };

        var result = await _getDocumentHandler.HandleAsync(query, cancellationToken);
        
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost("{id}/analyze")]
    public async Task<ActionResult> TriggerAnalysis(Guid id, CancellationToken cancellationToken)
    {
        var command = new TriggerAnalysisCommand { DocumentId = id };
        
        try
        {
            var result = await _triggerAnalysisHandler.HandleAsync(command, cancellationToken);
            if (result)
                return Accepted();
            else
                return BadRequest("Failed to trigger analysis");
        }
        catch (NotImplementedException)
        {
            return StatusCode(501, "Analysis pipeline not yet implemented");
        }
    }

    [HttpGet("{id}/analysis")]
    public async Task<ActionResult<DocumentAnalysisDto>> GetAnalysis(
        Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetDocumentQuery
        {
            DocumentId = id,
            IncludeAnalysis = true
        };

        var result = await _getDocumentHandler.HandleAsync(query, cancellationToken);
        
        if (result == null)
            return NotFound("Document not found");
            
        if (result.Analysis == null)
            return NotFound("Analysis not found for this document");

        return Ok(result.Analysis);
    }
}