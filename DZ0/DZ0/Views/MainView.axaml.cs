using Avalonia;
using Avalonia.Controls;
using DZ0.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DZ0.Views;

public partial class MainView : UserControl
{
    public List<Team> Teams { get; set; } = new();
    public List<Quest> Quests { get; set; } = new();
    public List<Booking> Bookings { get; set; } = new();

    public MainView()
    {
        InitializeComponent();

        DataContext = this;

        using var db = new AppDbContext();

        db.Database.EnsureCreated();
        DbSeed.Seed(db);

        Teams = db.Teams.ToList();
        Quests = db.Quests.ToList();

        Bookings = db.Bookings
            .Include(b => b.Team)
            .Include(b => b.Quest)
            .ToList();
    }
}