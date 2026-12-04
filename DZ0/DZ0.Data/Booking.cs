using System;

namespace DZ0.Data;

public class Booking
{
    public int Id { get; set; }

    public int TeamId { get; set; }
    public int QuestId { get; set; }

    public DateTime BookingDate { get; set; }
    public int PaidAmount { get; set; }

    public Team Team { get; set; } = null!;
    public Quest Quest { get; set; } = null!;

    public override string ToString() =>
        $"Бронь #{Id}: {Team.Name} -> {Quest.Title} ({BookingDate:dd.MM.yyyy HH:mm}), оплата: {PaidAmount} руб.";
}