using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using AutoCalendar.Models;
using AutoCalendar.Services;

namespace AutoCalendar.ViewModels;

public class CalendarViewModel : BaseViewModel
{
    private readonly CalendarService _calendarService;

    private List<CalendarEvent> _allEvents = new();

    private CalendarEvent? _editingEvent;

    // Fields

    private string _eventTitle = string.Empty;
    private string _location = string.Empty;
    private string _action = string.Empty;

    private DateTime _selectedDate = DateTime.Today;

    private TimeSpan _startTime = TimeSpan.FromHours(9);
    private TimeSpan _endTime = TimeSpan.FromHours(10);

    private bool _isBusy;
    private string _errorMessage = string.Empty;

    // Properties

    public ObservableCollection<CalendarEvent> Events { get; }
        = new();

    public string EventTitle
    {
        get => _eventTitle;
        set
        {
            if (_eventTitle == value) return;
            _eventTitle = value;
            OnPropertyChanged();
        }
    }

    public string Location
    {
        get => _location;
        set
        {
            if (_location == value) return;
            _location = value;
            OnPropertyChanged();
        }
    }

    public string Action
    {
        get => _action;
        set
        {
            if (_action == value) return;
            _action = value;
            OnPropertyChanged();
        }
    }

    public DateTime SelectedDate
    {
        get => _selectedDate;
        set
        {
            if (_selectedDate == value) return;
            _selectedDate = value;

            OnPropertyChanged();
            FilterEvents();
        }
    }

    public TimeSpan StartTime
    {
        get => _startTime;
        set
        {
            if (_startTime == value) return;
            _startTime = value;
            OnPropertyChanged();
        }
    }

    public TimeSpan EndTime
    {
        get => _endTime;
        set
        {
            if (_endTime == value) return;
            _endTime = value;
            OnPropertyChanged();
        }
    }

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (_isBusy == value) return;
            _isBusy = value;
            OnPropertyChanged();
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (_errorMessage == value) return;
            _errorMessage = value;
            OnPropertyChanged();
        }
    }

    // Commands

    public ICommand LoadEventsCommand { get; }

    public ICommand SaveEventCommand { get; }

    public ICommand DeleteEventCommand { get; }

    public ICommand EditEventCommand { get; }

    public ICommand NextDayCommand { get; }

    public ICommand PreviousDayCommand { get; }

    public ICommand ClearFieldsCommand { get; }

    // Constructor

    public CalendarViewModel(CalendarService calendarService)
    {
        Title = "Calendar";

        _calendarService = calendarService;

        LoadEventsCommand = new Command(
            async () => await LoadEventsAsync());

        SaveEventCommand = new Command(
            async () => await SaveEventAsync());

        DeleteEventCommand = new Command<CalendarEvent>(
            async item => await DeleteEventAsync(item));

        EditEventCommand = new Command<CalendarEvent>(
            EditEvent);

        NextDayCommand = new Command(() =>
        {
            if (!IsBusy)
                SelectedDate = SelectedDate.AddDays(1);
        });

        PreviousDayCommand = new Command(() =>
        {
            if (!IsBusy)
                SelectedDate = SelectedDate.AddDays(-1);
        });

        ClearFieldsCommand = new Command(() =>
        {
            if (!IsBusy)
                ClearFields();
        });
    }

    // Load events

    public async Task LoadEventsAsync()
    {
        await ExecuteAsync(RefreshEventsAsync);
    }

    private async Task RefreshEventsAsync()
    {
        _allEvents = await _calendarService.GetEventsAsync();

        FilterEvents();
    }

    // Filter events by selected date

    private void FilterEvents()
    {
        Events.Clear();

        DateTime dayStart = SelectedDate.Date;
        DateTime dayEnd = dayStart.AddDays(1);

        var filteredEvents = _allEvents
            .Where(item => item.StartTime < dayEnd &&
                           item.EndTime > dayStart)
            .OrderBy(item => item.StartTime);

        foreach (var item in filteredEvents)
        {
            Events.Add(item);
        }
    }

    // Save event

    private async Task SaveEventAsync()
    {
        await ExecuteAsync(async () =>
        {
            if (string.IsNullOrWhiteSpace(EventTitle))
            {
                ErrorMessage = "Title is required";
                return;
            }

            if (EndTime <= StartTime)
            {
                ErrorMessage = "Invalid event time";
                return;
            }

            var calendarEvent = new CalendarEvent
            {
                Id = _editingEvent?.Id ?? 0,
                Title = EventTitle,
                Location = Location,
                Action = Action,

                StartTime = SelectedDate.Date + StartTime,
                EndTime = SelectedDate.Date + EndTime,

                IsCompleted = _editingEvent?.IsCompleted ?? false
            };

            if (_editingEvent == null)
            {
                await _calendarService.AddEventAsync(calendarEvent);
            }
            else
            {
                await _calendarService.UpdateEventAsync(calendarEvent);
            }

            ClearFields();

            await RefreshEventsAsync();
        });
    }

    // Delete event

    private async Task DeleteEventAsync(CalendarEvent item)
    {
        if (item == null) return;

        await ExecuteAsync(async () =>
        {
            await _calendarService.DeleteEventAsync(item);

            if (_editingEvent?.Id == item.Id)
                ClearFields();

            await RefreshEventsAsync();
        });
    }

    // Edit event

    private void EditEvent(CalendarEvent item)
    {
        if (item == null || IsBusy) return;

        _editingEvent = item;

        EventTitle = item.Title;
        Location = item.Location;
        Action = item.Action;

        SelectedDate = item.StartTime.Date;
        StartTime = item.StartTime.TimeOfDay;
        EndTime = item.EndTime.TimeOfDay;
    }

    // Reset form

    private void ClearFields()
    {
        _editingEvent = null;

        EventTitle = string.Empty;
        Location = string.Empty;
        Action = string.Empty;

        StartTime = TimeSpan.FromHours(9);
        EndTime = TimeSpan.FromHours(10);

        ErrorMessage = string.Empty;
    }

    // Handle asynchronous operations

    private async Task ExecuteAsync(Func<Task> operation)
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            await operation();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}