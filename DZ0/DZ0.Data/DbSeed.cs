using System;
using System.Linq;

namespace DZ0.Data;

public static class DbSeed
{
    public static void Seed(AppDbContext db)
    {
        if (db.Teams.Any()) return;

        var teams = new[]
        {
            new Team { Name = "Охотники за привидениями", ContactPhone = "+79001112233", MemberCount = 4 },
            new Team { Name = "Бравые ребята", ContactPhone = "+79004445566", MemberCount = 3 },
            new Team { Name = "Ночные волки", ContactPhone = "+79007778899", MemberCount = 5 },
            new Team { Name = "Детективное агентство", ContactPhone = "+79001234567", MemberCount = 2 }
        };
        db.Teams.AddRange(teams);
        db.SaveChanges();

        var quests = new[]
        {
            new Quest { Title = "Заброшенная больница", DifficultyLevel = "Хардкор", DurationMinutes = 60 },
            new Quest { Title = "Проклятый особняк", DifficultyLevel = "Средний", DurationMinutes = 45 },
            new Quest { Title = "Лаборатория X", DifficultyLevel = "Лёгкий", DurationMinutes = 30 },
            new Quest { Title = "Подземелье теней", DifficultyLevel = "Самый сложный", DurationMinutes = 90 }
        };
        db.Quests.AddRange(quests);
        db.SaveChanges();

        var bookings = new[]
        {
            new Booking
            {
                Team = teams[0],
                Quest = quests[0],
                BookingDate = new DateTime(2026, 12, 10, 18, 0, 0),
                PaidAmount = 3500
            },
            new Booking
            {
                Team = teams[1],
                Quest = quests[1],
                BookingDate = new DateTime(2026, 12, 11, 20, 0, 0),
                PaidAmount = 2800
            },
            new Booking
            {
                Team = teams[2],
                Quest = quests[2],
                BookingDate = new DateTime(2026, 12, 12, 16, 30, 0),
                PaidAmount = 2000
            },
            new Booking
            {
                Team = teams[0],
                Quest = quests[3],
                BookingDate = new DateTime(2026, 12, 15, 22, 0, 0),
                PaidAmount = 5000
            }
        };
        db.Bookings.AddRange(bookings);
        db.SaveChanges();
    }
}