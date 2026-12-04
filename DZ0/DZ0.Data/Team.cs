using System.Collections.Generic;

namespace DZ0.Data;

public class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public int MemberCount { get; set; }

    public List<Booking> Bookings { get; set; } = new();

    public override string ToString() => $"{Name} ({MemberCount} чел., тел: {ContactPhone})";
}