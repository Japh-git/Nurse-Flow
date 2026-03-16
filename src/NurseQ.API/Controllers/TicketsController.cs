using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using NurseQ.API.DTOs;
using NurseQ.Domain.Entities;
using NurseQ.Domain.Enums;
using NurseQ.Domain.Interfaces;
using NurseQ.Infrastructure.Hubs;

namespace NurseQ.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketRepository _ticketRepo;
    private readonly IHubContext<QueueHub> _hubContext;

    public TicketsController(ITicketRepository ticketRepo, IHubContext<QueueHub> hubContext)
    {
        _ticketRepo = ticketRepo;
        _hubContext = hubContext;
    }

    [HttpPost]
    public async Task<ActionResult<TicketResponse>> CreateTicket([FromBody] CreateTicketRequest request)
    {
        var ticketNumber = await _ticketRepo.GenerateTicketNumberAsync();
        var ticket = new Ticket
        {
            TicketNumber = ticketNumber,
            PatientName = request.PatientName,
            Reason = request.Reason,
            Priority = request.Priority,
            Status = TicketStatus.Waiting
        };

        var created = await _ticketRepo.CreateAsync(ticket);
        await NotifyQueueUpdate();

        var waiting = await _ticketRepo.GetWaitingTicketsAsync();
        var position = waiting.ToList().FindIndex(t => t.Id == created.Id) + 1;

        return CreatedAtAction(nameof(GetTicket), new { id = created.Id }, MapToResponse(created, position));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TicketResponse>> GetTicket(Guid id)
    {
        var ticket = await _ticketRepo.GetByIdAsync(id);
        if (ticket == null) return NotFound();

        var waiting = await _ticketRepo.GetWaitingTicketsAsync();
        var position = waiting.ToList().FindIndex(t => t.Id == id) + 1;

        return Ok(MapToResponse(ticket, position));
    }

    [HttpGet("by-number/{ticketNumber}")]
    public async Task<ActionResult<TicketResponse>> GetTicketByNumber(string ticketNumber)
    {
        var ticket = await _ticketRepo.GetByTicketNumberAsync(ticketNumber);
        if (ticket == null) return NotFound();

        var waiting = await _ticketRepo.GetWaitingTicketsAsync();
        var position = waiting.ToList().FindIndex(t => t.Id == ticket.Id) + 1;

        return Ok(MapToResponse(ticket, position));
    }

    [HttpGet("waiting")]
    public async Task<ActionResult<IEnumerable<TicketResponse>>> GetWaitingTickets()
    {
        var tickets = (await _ticketRepo.GetWaitingTicketsAsync()).ToList();
        var responses = tickets.Select((t, i) => MapToResponse(t, i + 1));
        return Ok(responses);
    }

    [HttpGet("today")]
    public async Task<ActionResult<IEnumerable<TicketResponse>>> GetTodayTickets()
    {
        var tickets = (await _ticketRepo.GetTodayTicketsAsync()).ToList();
        var waitingList = (await _ticketRepo.GetWaitingTicketsAsync()).ToList();
        var responses = tickets.Select(t =>
        {
            var pos = waitingList.FindIndex(w => w.Id == t.Id) + 1;
            return MapToResponse(t, pos);
        });
        return Ok(responses);
    }

    [HttpPost("{id:guid}/call")]
    public async Task<ActionResult<TicketResponse>> CallTicket(Guid id, [FromBody] CallTicketRequest request)
    {
        var ticket = await _ticketRepo.GetByIdAsync(id);
        if (ticket == null) return NotFound();

        ticket.Status = TicketStatus.InProgress;
        ticket.CalledAt = DateTime.UtcNow;
        ticket.AssignedNurseId = request.NurseId;

        await _ticketRepo.UpdateAsync(ticket);
        await NotifyQueueUpdate();
        await _hubContext.Clients.Group("WaitingRoom")
            .SendAsync("TicketCalled", ticket.TicketNumber);

        return Ok(MapToResponse(ticket, 0));
    }

    [HttpPost("{id:guid}/complete")]
    public async Task<ActionResult<TicketResponse>> CompleteTicket(Guid id)
    {
        var ticket = await _ticketRepo.GetByIdAsync(id);
        if (ticket == null) return NotFound();

        ticket.Status = TicketStatus.Completed;
        ticket.CompletedAt = DateTime.UtcNow;

        await _ticketRepo.UpdateAsync(ticket);
        await NotifyQueueUpdate();

        return Ok(MapToResponse(ticket, 0));
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<TicketResponse>> CancelTicket(Guid id)
    {
        var ticket = await _ticketRepo.GetByIdAsync(id);
        if (ticket == null) return NotFound();

        ticket.Status = TicketStatus.Cancelled;
        await _ticketRepo.UpdateAsync(ticket);
        await NotifyQueueUpdate();

        return Ok(MapToResponse(ticket, 0));
    }

    [HttpPost("{id:guid}/noshow")]
    public async Task<ActionResult<TicketResponse>> NoShowTicket(Guid id)
    {
        var ticket = await _ticketRepo.GetByIdAsync(id);
        if (ticket == null) return NotFound();

        ticket.Status = TicketStatus.NoShow;
        await _ticketRepo.UpdateAsync(ticket);
        await NotifyQueueUpdate();

        return Ok(MapToResponse(ticket, 0));
    }

    [HttpGet("stats")]
    public async Task<ActionResult<QueueStatsResponse>> GetStats()
    {
        var stats = await _ticketRepo.GetQueueStatsAsync();
        return Ok(new QueueStatsResponse(
            stats.WaitingCount,
            stats.InProgressCount,
            stats.CompletedCount,
            stats.TotalToday,
            stats.AverageWaitTime?.ToString(@"mm\:ss"),
            stats.CurrentTicket
        ));
    }

    private async Task NotifyQueueUpdate()
    {
        var stats = await _ticketRepo.GetQueueStatsAsync();
        var waitingTickets = await _ticketRepo.GetWaitingTicketsAsync();
        await _hubContext.Clients.Group("WaitingRoom").SendAsync("QueueUpdated", stats);
        await _hubContext.Clients.Group("NursePanel").SendAsync("QueueUpdated", stats);
        await _hubContext.Clients.Group("WaitingRoom").SendAsync("WaitingListUpdated", waitingTickets);
        await _hubContext.Clients.Group("NursePanel").SendAsync("WaitingListUpdated", waitingTickets);
    }

    private static TicketResponse MapToResponse(Ticket ticket, int position) => new(
        ticket.Id,
        ticket.TicketNumber,
        ticket.PatientName,
        ticket.Reason,
        ticket.Status.ToString(),
        ticket.Priority.ToString(),
        ticket.CreatedAt,
        ticket.CalledAt,
        ticket.CompletedAt,
        ticket.AssignedNurse?.FullName,
        position
    );
}
