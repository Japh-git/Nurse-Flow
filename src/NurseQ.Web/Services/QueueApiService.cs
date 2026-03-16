using System.Net.Http.Json;
using NurseQ.Domain.Enums;

namespace NurseQ.Web.Services;

public class QueueApiService
{
    private readonly HttpClient _http;

    public QueueApiService(HttpClient http)
    {
        _http = http;
    }

    // Tickets
    public async Task<TicketDto?> CreateTicketAsync(CreateTicketDto request)
        => await PostAsync<TicketDto>("api/tickets", request);

    public async Task<TicketDto?> GetTicketAsync(Guid id)
        => await _http.GetFromJsonAsync<TicketDto>($"api/tickets/{id}");

    public async Task<List<TicketDto>> GetWaitingTicketsAsync()
        => await _http.GetFromJsonAsync<List<TicketDto>>("api/tickets/waiting") ?? [];

    public async Task<List<TicketDto>> GetTodayTicketsAsync()
        => await _http.GetFromJsonAsync<List<TicketDto>>("api/tickets/today") ?? [];

    public async Task<QueueStatsDto?> GetStatsAsync()
        => await _http.GetFromJsonAsync<QueueStatsDto>("api/tickets/stats");

    public async Task<TicketDto?> CallTicketAsync(Guid ticketId, Guid nurseId)
        => await PostAsync<TicketDto>($"api/tickets/{ticketId}/call", new { NurseId = nurseId });

    public async Task<TicketDto?> CompleteTicketAsync(Guid ticketId)
        => await PostAsync<TicketDto>($"api/tickets/{ticketId}/complete", new { });

    public async Task<TicketDto?> CancelTicketAsync(Guid ticketId)
        => await PostAsync<TicketDto>($"api/tickets/{ticketId}/cancel", new { });

    public async Task<TicketDto?> NoShowTicketAsync(Guid ticketId)
        => await PostAsync<TicketDto>($"api/tickets/{ticketId}/noshow", new { });

    // Auth
    public async Task<LoginResponseDto?> LoginAsync(string username, string password)
        => await PostAsync<LoginResponseDto>("api/auth/login", new { Username = username, Password = password });

    private async Task<T?> PostAsync<T>(string url, object payload)
    {
        var response = await _http.PostAsJsonAsync(url, payload);
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<T>();
        return default;
    }
}

// DTOs matching API responses
public record TicketDto(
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

public record CreateTicketDto(string PatientName, string? Reason, TicketPriority Priority = TicketPriority.Normal);

public record QueueStatsDto(
    int WaitingCount,
    int InProgressCount,
    int CompletedCount,
    int TotalToday,
    string? AverageWaitTime,
    string? CurrentTicket
);

public record LoginResponseDto(Guid Id, string FullName, string Username);
