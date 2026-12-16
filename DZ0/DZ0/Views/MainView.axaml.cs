using Avalonia.Controls;
using DZ0.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;

namespace DZ0.Views;

public partial class MainView : UserControl
{
    public ObservableCollection<Team> Teams { get; } = new();
    public ObservableCollection<Quest> Quests { get; } = new();
    public ObservableCollection<Booking> Bookings { get; } = new();

    public MainView()
    {
        InitializeComponent();
        DataContext = this;

        using var db = new AppDbContext();
        db.Database.EnsureCreated();
        DbSeed.Seed(db);

        foreach (var t in db.Teams) Teams.Add(t);
        foreach (var q in db.Quests) Quests.Add(q);
        foreach (var b in db.Bookings.Include(b => b.Team).Include(b => b.Quest))
            Bookings.Add(b);
    }
}