using NurseQ.Domain.Enums;

namespace NurseQ.API.DTOs;

public record CreateTicketRequest(string PatientName, string? Reason, TicketPriority Priority = TicketPriority.Normal);

public record TicketResponse(
    Guid Id,
    string TicketNumber,
    string PatientName,
    string? Reason,
    string Status,
    string Priority,
    DateTime CreatedAt,
    DateTime? CalledAt,
    DateTime? CompletedAt,
    string? AssignedNurseName,
    int PositionInQueue
);

public record CallTicketRequest(Guid NurseId);

public record LoginRequest(string Username, string Password);

public record LoginResponse(Guid Id, string FullName, string Username);

public record QueueStatsResponse(
    int WaitingCount,
    int InProgressCount,
    int CompletedCount,
    int TotalToday,
    string? AverageWaitTime,
    string? CurrentTicket
);
