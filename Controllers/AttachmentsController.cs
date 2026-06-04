using Microsoft.AspNetCore.Mvc;
using TrelloCloneAPI.DTOs;
using TrelloCloneAPI.Services;

namespace TrelloCloneAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttachmentsController : ControllerBase
{
    private readonly IAttachmentService _attachmentService;

    public AttachmentsController(IAttachmentService attachmentService)
    {
        _attachmentService = attachmentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var attachments = await _attachmentService.GetAllAsync();
        return Ok(attachments);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var attachment = await _attachmentService.GetByIdAsync(id);
        return attachment is null ? NotFound() : Ok(attachment);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateAttachmentDto dto)
    {
        var attachment = await _attachmentService.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = attachment.Id }, attachment);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _attachmentService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
