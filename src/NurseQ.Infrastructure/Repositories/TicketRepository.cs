using Microsoft.EntityFrameworkCore;
using NurseQ.Domain.Entities;
using NurseQ.Domain.Enums;
using NurseQ.Domain.Interfaces;
using NurseQ.Infrastructure.Data;

namespace NurseQ.Infrastructure.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly NurseQDbContext _context;

    public TicketRepository(NurseQDbContext context)
    {
        _context = context;
    }

    public async Task<Ticket> CreateAsync(Ticket ticket)
    {
        ticket.Id = Guid.NewGuid();
        ticket.CreatedAt = DateTime.UtcNow;
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();
        return ticket;
    }

    public async Task<Ticket?> GetByIdAsync(Guid id)
    {
        return await _context.Tickets
            .Include(t => t.AssignedNurse)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Ticket?> GetByTicketNumberAsync(string ticketNumber)
    {
        return await _context.Tickets
            .Include(t => t.AssignedNurse)
            .FirstOrDefaultAsync(t => t.TicketNumber == ticketNumber);
    }

    public async Task<IEnumerable<Ticket>> GetByStatusAsync(TicketStatus status)
    {
        return await _context.Tickets
            .Include(t => t.AssignedNurse)
            .Where(t => t.Status == status)
            .OrderBy(t => t.Priority == TicketPriority.Urgent ? 0 : 1)
            .ThenBy(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Ticket>> GetTodayTicketsAsync()
    {
        var today = DateTime.UtcNow.Date;
        return await _context.Tickets
            .Include(t => t.AssignedNurse)
            .Where(t => t.CreatedAt.Date == today)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Ticket>> GetWaitingTicketsAsync()
    {
        return await _context.Tickets
            .Include(t => t.AssignedNurse)
            .Where(t => t.Status == TicketStatus.Waiting || t.Status == TicketStatus.InProgress)
            .OrderBy(t => t.Status == TicketStatus.InProgress ? 0 : 1)
            .ThenBy(t => t.Priority == TicketPriority.Urgent ? 0 : 1)
            .ThenBy(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<Ticket> UpdateAsync(Ticket ticket)
    {
        _context.Tickets.Update(ticket);
        await _context.SaveChangesAsync();
        return ticket;
    }

    public async Task<string> GenerateTicketNumberAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var counter = await _context.QueueCounters
            .FirstOrDefaultAsync(q => q.Date == today);

        if (counter == null)
        {
            counter = new QueueCounter { Date = today, LastNumber = 1 };
            _context.QueueCounters.Add(counter);
        }
        else
        {
            counter.LastNumber++;
        }

        await _context.SaveChangesAsync();
        return $"NQ-{today:yyyyMMdd}-{counter.LastNumber:D3}";
    }

    public async Task<QueueStats> GetQueueStatsAsync()
    {
        var today = DateTime.UtcNow.Date;
        var todayTickets = await _context.Tickets
            .Where(t => t.CreatedAt.Date == today)
            .ToListAsync();

        var completedTickets = todayTickets
            .Where(t => t.Status == TicketStatus.Completed && t.CalledAt.HasValue)
            .ToList();

        var avgWait = completedTickets.Count > 0
            ? TimeSpan.FromMinutes(completedTickets.Average(t => (t.CalledAt!.Value - t.CreatedAt).TotalMinutes))
            : (TimeSpan?)null;

        var currentTicket = todayTickets
            .Where(t => t.Status == TicketStatus.InProgress)
            .OrderByDescending(t => t.CalledAt)
            .FirstOrDefault();

        return new QueueStats
        {
            WaitingCount = todayTickets.Count(t => t.Status == TicketStatus.Waiting),
            InProgressCount = todayTickets.Count(t => t.Status == TicketStatus.InProgress),
            CompletedCount = todayTickets.Count(t => t.Status == TicketStatus.Completed),
            TotalToday = todayTickets.Count,
            AverageWaitTime = avgWait,
            CurrentTicket = currentTicket?.TicketNumber
        };
    }
}
