using NurseQ.Domain.Enums;

namespace NurseQ.Domain.Entities;

public class Ticket
{
    public Guid Id { get; set; }
    public string TicketNumber { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public TicketStatus Status { get; set; } = TicketStatus.Waiting;
    public TicketPriority Priority { get; set; } = TicketPriority.Normal;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CalledAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public Guid? AssignedNurseId { get; set; }
    public Nurse? AssignedNurse { get; set; }
}
