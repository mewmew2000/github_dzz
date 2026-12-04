using DZ0.Data;
using Microsoft.EntityFrameworkCore;

Console.WriteLine($"Путь к базе данных: {AppDbContext.DbPath}");

using var db = new AppDbContext();
db.Database.EnsureCreated();

DbSeed.Seed(db);

Console.WriteLine("\nКоманды");
foreach (var team in db.Teams)
{
    Console.WriteLine(team);
}

Console.WriteLine("\nКвесты");
foreach (var quest in db.Quests)
{
    Console.WriteLine(quest);
}

Console.WriteLine("\nБронирования");
var bookings = db.Bookings
    .Include(b => b.Team)
    .Include(b => b.Quest)
    .ToList();

foreach (var booking in bookings)
{
    Console.WriteLine(booking);
}

Console.WriteLine("\nНажмите любую клавишу для выхода");
Console.ReadKey();