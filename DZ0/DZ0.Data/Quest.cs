using System.Collections.Generic;

namespace DZ0.Data;

public class Quest
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string DifficultyLevel { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }

    public List<Booking> Bookings { get; set; } = new();

    public override string ToString() => $"{Title} [{DifficultyLevel}] - {DurationMinutes} мин.";
}