using Microsoft.EntityFrameworkCore;
using TrelloCloneAPI.Data;
using TrelloCloneAPI.DTOs;
using TrelloCloneAPI.Models;

namespace TrelloCloneAPI.Services;

public interface IAttachmentService
{
    Task<IEnumerable<AttachmentDto>> GetAllAsync();
    Task<AttachmentDto?> GetByIdAsync(Guid id);
    Task<AttachmentDto> CreateAsync(CreateAttachmentDto dto);
    Task<bool> DeleteAsync(Guid id);
}

public class AttachmentService : IAttachmentService
{
    private readonly TrelloDbContext _context;

    public AttachmentService(TrelloDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AttachmentDto>> GetAllAsync()
    {
        return await _context.Attachments
            .Select(a => new AttachmentDto(a.Id, a.CardId, a.FileName, a.FilePath, a.UploadedAt))
            .ToListAsync();
    }

    public async Task<AttachmentDto?> GetByIdAsync(Guid id)
    {
        var attachment = await _context.Attachments.FindAsync(id);
        return attachment is null ? null : new AttachmentDto(attachment.Id, attachment.CardId, attachment.FileName, attachment.FilePath, attachment.UploadedAt);
    }

    public async Task<AttachmentDto> CreateAsync(CreateAttachmentDto dto)
    {
        var attachment = new Attachment
        {
            Id = Guid.NewGuid(),
            CardId = dto.CardId,
            FileName = dto.FileName,
            FilePath = dto.FilePath,
            UploadedAt = DateTime.UtcNow
        };

        _context.Attachments.Add(attachment);
        await _context.SaveChangesAsync();
        return new AttachmentDto(attachment.Id, attachment.CardId, attachment.FileName, attachment.FilePath, attachment.UploadedAt);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var attachment = await _context.Attachments.FindAsync(id);
        if (attachment is null) return false;

        _context.Attachments.Remove(attachment);
        await _context.SaveChangesAsync();
        return true;
    }
}
