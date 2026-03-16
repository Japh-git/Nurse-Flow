namespace NurseQ.Domain.Entities;

/// <summary>
/// Tracks the daily ticket counter for generating sequential ticket numbers.
/// </summary>
public class QueueCounter
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public int LastNumber { get; set; }
}
