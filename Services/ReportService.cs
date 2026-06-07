using Microsoft.EntityFrameworkCore;
using TrelloCloneAPI.Data;
using TrelloCloneAPI.DTOs;

namespace TrelloCloneAPI.Services;

public interface IReportService
{
    Task<DashboardReportDto> GetDashboardReportAsync();
}

public class ReportService : IReportService
{
    private readonly TrelloDbContext _context;

    public ReportService(TrelloDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardReportDto> GetDashboardReportAsync()
    {
        var totalWorkspaces = await _context.Workspaces.CountAsync();
        var totalBoards = await _context.Boards.CountAsync();
        var totalLists = await _context.Lists.CountAsync();
        var totalCards = await _context.Cards.CountAsync();

        var toDoTasks = await _context.Cards.CountAsync(c => string.Equals(c.Status, "ToDo", StringComparison.OrdinalIgnoreCase) || c.Status == null);
        var inProgressTasks = await _context.Cards.CountAsync(c => string.Equals(c.Status, "InProgress", StringComparison.OrdinalIgnoreCase));
        var completedTasks = await _context.Cards.CountAsync(c => string.Equals(c.Status, "Done", StringComparison.OrdinalIgnoreCase));
        var overdueTasks = await _context.Cards.CountAsync(c => c.DueDate != null && c.DueDate < DateTime.UtcNow && !string.Equals(c.Status, "Done", StringComparison.OrdinalIgnoreCase));

        var highPriorityTasks = await _context.Cards.CountAsync(c => string.Equals(c.Priority, "High", StringComparison.OrdinalIgnoreCase));
        var mediumPriorityTasks = await _context.Cards.CountAsync(c => string.Equals(c.Priority, "Medium", StringComparison.OrdinalIgnoreCase));
        var lowPriorityTasks = await _context.Cards.CountAsync(c => string.Equals(c.Priority, "Low", StringComparison.OrdinalIgnoreCase));

        var statusBreakdown = await _context.Cards
            .GroupBy(c => c.Status ?? "ToDo")
            .Select(g => new ChartSegmentDto(g.Key, g.Count()))
            .ToListAsync();

        var priorityBreakdown = await _context.Cards
            .GroupBy(c => c.Priority ?? "Unspecified")
            .Select(g => new ChartSegmentDto(g.Key, g.Count()))
            .ToListAsync();

        var assigneeBreakdown = await _context.Cards
            .Where(c => c.AssignedUserId != null)
            .Join(_context.Users,
                card => card.AssignedUserId,
                user => user.Id,
                (card, user) => new { user.Email })
            .GroupBy(x => x.Email ?? "Unknown")
            .Select(g => new ChartSegmentDto(g.Key, g.Count()))
            .ToListAsync();

        var averageCardsPerList = totalLists > 0 ? Math.Round(totalCards / (double)totalLists, 2) : 0;

        return new DashboardReportDto(
            totalWorkspaces,
            totalBoards,
            totalLists,
            totalCards,
            averageCardsPerList,
            completedTasks,
            inProgressTasks,
            toDoTasks,
            overdueTasks,
            highPriorityTasks,
            mediumPriorityTasks,
            lowPriorityTasks,
            statusBreakdown,
            priorityBreakdown,
            assigneeBreakdown);
    }
}
