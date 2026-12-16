using Avalonia.Controls;
using Avalonia.Interactivity;
using DZ0.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace DZ0.Views;

public partial class MainView : UserControl, INotifyPropertyChanged
{
    public ObservableCollection<Team> Teams { get; } = new();
    public ObservableCollection<Quest> Quests { get; } = new();
    public ObservableCollection<Booking> Bookings { get; } = new();

    private string _newTeamName, _newTeamPhone, _newTeamCount;
    private string _newQuestTitle, _newQuestDiff, _newQuestDuration;
    private string _newBookingAmount;
    private DateTimeOffset? _newBookingDate;
    private string _message;

    private Team _selectedTeam, _selectedTeamForBooking;
    private Quest _selectedQuest, _selectedQuestForBooking;
    private Booking _selectedBooking;

    public string NewTeamName { get => _newTeamName; set { _newTeamName = value; OnPropertyChanged(); } }
    public string NewTeamPhone { get => _newTeamPhone; set { _newTeamPhone = value; OnPropertyChanged(); } }
    public string NewTeamCount { get => _newTeamCount; set { _newTeamCount = value; OnPropertyChanged(); } }

    public string NewQuestTitle { get => _newQuestTitle; set { _newQuestTitle = value; OnPropertyChanged(); } }
    public string NewQuestDiff { get => _newQuestDiff; set { _newQuestDiff = value; OnPropertyChanged(); } }
    public string NewQuestDuration { get => _newQuestDuration; set { _newQuestDuration = value; OnPropertyChanged(); } }

    public string NewBookingAmount { get => _newBookingAmount; set { _newBookingAmount = value; OnPropertyChanged(); } }
    public DateTimeOffset? NewBookingDate { get => _newBookingDate; set { _newBookingDate = value; OnPropertyChanged(); } }

    public Team SelectedTeam { get => _selectedTeam; set { _selectedTeam = value; OnPropertyChanged(); LoadTeamToFields(); } }
    public Team SelectedTeamForBooking { get => _selectedTeamForBooking; set { _selectedTeamForBooking = value; OnPropertyChanged(); } }

    public Quest SelectedQuest { get => _selectedQuest; set { _selectedQuest = value; OnPropertyChanged(); LoadQuestToFields(); } }
    public Quest SelectedQuestForBooking { get => _selectedQuestForBooking; set { _selectedQuestForBooking = value; OnPropertyChanged(); } }

    public Booking SelectedBooking { get => _selectedBooking; set { _selectedBooking = value; OnPropertyChanged(); } }

    public string Message { get => _message; set { _message = value; OnPropertyChanged(); } }

    public ICommand AddTeamCommand { get; }
    public ICommand DeleteTeamCommand { get; }
    public ICommand UpdateTeamCommand { get; }

    public ICommand AddQuestCommand { get; }
    public ICommand DeleteQuestCommand { get; }
    public ICommand UpdateQuestCommand { get; }

    public ICommand AddBookingCommand { get; }
    public ICommand DeleteBookingCommand { get; }

    public MainView()
    {
        InitializeComponent();
        DataContext = this;

        AddTeamCommand = new RelayCommand(_ => AddTeam());
        DeleteTeamCommand = new RelayCommand(_ => DeleteTeam());
        UpdateTeamCommand = new RelayCommand(_ => UpdateTeam());

        AddQuestCommand = new RelayCommand(_ => AddQuest());
        DeleteQuestCommand = new RelayCommand(_ => DeleteQuest());
        UpdateQuestCommand = new RelayCommand(_ => UpdateQuest());

        AddBookingCommand = new RelayCommand(_ => AddBooking());
        DeleteBookingCommand = new RelayCommand(_ => DeleteBooking());

        RefreshData();
    }

    private void RefreshData()
    {
        using var db = new AppDbContext();
        db.Database.EnsureCreated();
        DbSeed.Seed(db);

        Teams.Clear();
        foreach (var t in db.Teams) Teams.Add(t);

        Quests.Clear();
        foreach (var q in db.Quests) Quests.Add(q);

        Bookings.Clear();
        foreach (var b in db.Bookings.Include(b => b.Team).Include(b => b.Quest)) Bookings.Add(b);
    }


    private void AddTeam()
    {
        if (string.IsNullOrWhiteSpace(NewTeamName)) { Message = "Введите название команды"; return; }
        if (!int.TryParse(NewTeamCount, out int count)) { Message = "Количество участников должно быть числом"; return; }

        try
        {
            using var db = new AppDbContext();
            db.Teams.Add(new Team { Name = NewTeamName, ContactPhone = NewTeamPhone, MemberCount = count });
            db.SaveChanges();
            Message = "Команда добавлена!";
            ClearTeamFields();
            RefreshData();
        }
        catch (Exception ex) { Message = $"Ошибка: {ex.Message}"; }
    }

    private void DeleteTeam()
    {
        if (SelectedTeam == null) { Message = "Выберите команду для удаления"; return; }

        try
        {
            using var db = new AppDbContext();
            var team = db.Teams.Find(SelectedTeam.Id);
            if (team != null)
            {
                db.Teams.Remove(team);
                db.SaveChanges();
                Message = "Команда удалена!";
                RefreshData();
            }
        }
        catch (Exception ex) { Message = $"Ошибка при удалении: {ex.Message}"; }
    }

    private void LoadTeamToFields()
    {
        if (SelectedTeam != null)
        {
            NewTeamName = SelectedTeam.Name;
            NewTeamPhone = SelectedTeam.ContactPhone;
            NewTeamCount = SelectedTeam.MemberCount.ToString();
        }
    }

    private void UpdateTeam()
    {
        if (SelectedTeam == null) { Message = "Выберите команду для изменения"; return; }
        if (string.IsNullOrWhiteSpace(NewTeamName)) { Message = "Название не может быть пустым"; return; }

        try
        {
            using var db = new AppDbContext();
            var team = db.Teams.Find(SelectedTeam.Id);
            if (team != null)
            {
                team.Name = NewTeamName;
                team.ContactPhone = NewTeamPhone;
                team.MemberCount = int.Parse(NewTeamCount);
                db.SaveChanges();
                Message = "Команда обновлена!";
                RefreshData();
            }
        }
        catch (Exception ex) { Message = $"Ошибка: {ex.Message}"; }
    }

    private void ClearTeamFields()
    {
        NewTeamName = NewTeamPhone = NewTeamCount = "";
    }

    private void AddQuest()
    {
        if (string.IsNullOrWhiteSpace(NewQuestTitle)) { Message = "Введите название квеста"; return; }
        if (!int.TryParse(NewQuestDuration, out int dur)) { Message = "Длительность должна быть числом"; return; }

        try
        {
            using var db = new AppDbContext();
            db.Quests.Add(new Quest { Title = NewQuestTitle, DifficultyLevel = NewQuestDiff, DurationMinutes = dur });
            db.SaveChanges();
            Message = "Квест добавлен!";
            NewQuestTitle = NewQuestDiff = NewQuestDuration = "";
            RefreshData();
        }
        catch (Exception ex) { Message = $"Ошибка: {ex.Message}"; }
    }

    private void DeleteQuest()
    {
        if (SelectedQuest == null) { Message = "Выберите квест"; return; }
        try
        {
            using var db = new AppDbContext();
            var quest = db.Quests.Find(SelectedQuest.Id);
            if (quest != null) { db.Quests.Remove(quest); db.SaveChanges(); Message = "Квест удален!"; RefreshData(); }
        }
        catch (Exception ex) { Message = $"Ошибка: {ex.Message}"; }
    }

    private void LoadQuestToFields()
    {
        if (SelectedQuest != null)
        {
            NewQuestTitle = SelectedQuest.Title;
            NewQuestDiff = SelectedQuest.DifficultyLevel;
            NewQuestDuration = SelectedQuest.DurationMinutes.ToString();
        }
    }

    private void UpdateQuest()
    {
        if (SelectedQuest == null) { Message = "Выберите квест"; return; }
        try
        {
            using var db = new AppDbContext();
            var quest = db.Quests.Find(SelectedQuest.Id);
            if (quest != null)
            {
                quest.Title = NewQuestTitle;
                quest.DifficultyLevel = NewQuestDiff;
                quest.DurationMinutes = int.Parse(NewQuestDuration);
                db.SaveChanges();
                Message = "Квест обновлен!";
                RefreshData();
            }
        }
        catch (Exception ex) { Message = $"Ошибка: {ex.Message}"; }
    }


    private void AddBooking()
    {
        if (SelectedTeamForBooking == null || SelectedQuestForBooking == null)
        { Message = "Выберите команду и квест"; return; }
        if (!NewBookingDate.HasValue) { Message = "Выберите дату"; return; }
        if (!decimal.TryParse(NewBookingAmount, out decimal amount)) { Message = "Сумма должна быть числом"; return; }

        try
        {
            using var db = new AppDbContext();
            var booking = new Booking
            {
                TeamId = SelectedTeamForBooking.Id,
                QuestId = SelectedQuestForBooking.Id,
                BookingDate = NewBookingDate.Value.DateTime,
                PaidAmount = (int)amount
            };
            db.Bookings.Add(booking);
            db.SaveChanges();
            Message = "Бронирование создано!";
            NewBookingAmount = "";
            NewBookingDate = null;
            SelectedTeamForBooking = null;
            SelectedQuestForBooking = null;
            RefreshData();
        }
        catch (Exception ex) { Message = $"Ошибка: {ex.Message}"; }
    }

    private void DeleteBooking()
    {
        if (SelectedBooking == null) { Message = "Выберите бронирование"; return; }
        try
        {
            using var db = new AppDbContext();
            var booking = db.Bookings.Find(SelectedBooking.Id);
            if (booking != null) { db.Bookings.Remove(booking); db.SaveChanges(); Message = "Удалено!"; RefreshData(); }
        }
        catch (Exception ex) { Message = $"Ошибка: {ex.Message}"; }
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public class RelayCommand : ICommand
{
    private readonly Action<object> _execute;
    public RelayCommand(Action<object> execute) => _execute = execute;
    public bool CanExecute(object parameter) => true;
    public void Execute(object parameter) => _execute(parameter);
    public event EventHandler CanExecuteChanged;
}