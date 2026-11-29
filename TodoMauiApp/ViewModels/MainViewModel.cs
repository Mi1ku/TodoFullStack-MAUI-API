using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TodoMauiApp.Models;
using TodoMauiApp.Services;

namespace TodoMauiApp.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly TodoApiService _apiService;

    public MainViewModel(TodoApiService apiService)
    {
        _apiService = apiService;
    }

    [ObservableProperty]
    public partial string NewTaskTitle { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    public partial string ErrorMessage { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    public ObservableCollection<TodoItem> Tasks { get; } = [];
    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;
            var tasks = await _apiService.GetTasksAsync();
            Tasks.Clear();
            foreach (var task in tasks)
            {
                Tasks.Add(task);
            }
        }
        catch (InvalidOperationException exception)
        {
            ErrorMessage = exception.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddAsync()
    {
        if (IsBusy || string.IsNullOrWhiteSpace(NewTaskTitle))
        {
            return;
        }

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;
            var task = await _apiService.CreateTaskAsync(new TodoItem { Title = NewTaskTitle.Trim() });
            Tasks.Add(task);
            NewTaskTitle = string.Empty;
        }
        catch (InvalidOperationException exception)
        {
            ErrorMessage = exception.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task UpdateAsync(TodoItem task)
    {
        try
        {
            ErrorMessage = string.Empty;
            await _apiService.UpdateTaskAsync(task);
        }
        catch (InvalidOperationException exception)
        {
            ErrorMessage = exception.Message;
            await LoadCommand.ExecuteAsync(null);
        }
    }

    [RelayCommand]
    private async Task DeleteAsync(TodoItem task)
    {
        try
        {
            ErrorMessage = string.Empty;
            await _apiService.DeleteTaskAsync(task.Id);
            Tasks.Remove(task);
        }
        catch (InvalidOperationException exception)
        {
            ErrorMessage = exception.Message;
        }
    }
}
