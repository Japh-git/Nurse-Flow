namespace NurseQ.Domain.Entities;

public class Nurse
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Ticket> AssignedTickets { get; set; } = new List<Ticket>();

    public string FullName => $"{FirstName} {LastName}";
}
