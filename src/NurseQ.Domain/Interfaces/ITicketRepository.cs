using NurseQ.Domain.Entities;
using NurseQ.Domain.Enums;

namespace NurseQ.Domain.Interfaces;

public interface ITicketRepository
{
    Task<Ticket> CreateAsync(Ticket ticket);
    Task<Ticket?> GetByIdAsync(Guid id);
    Task<Ticket?> GetByTicketNumberAsync(string ticketNumber);
    Task<IEnumerable<Ticket>> GetByStatusAsync(TicketStatus status);
    Task<IEnumerable<Ticket>> GetTodayTicketsAsync();
    Task<IEnumerable<Ticket>> GetWaitingTicketsAsync();
    Task<Ticket> UpdateAsync(Ticket ticket);
    Task<string> GenerateTicketNumberAsync();
    Task<QueueStats> GetQueueStatsAsync();
}

public class QueueStats
{
    public int WaitingCount { get; set; }
    public int InProgressCount { get; set; }
    public int CompletedCount { get; set; }
    public int TotalToday { get; set; }
    public TimeSpan? AverageWaitTime { get; set; }
    public string? CurrentTicket { get; set; }
}
