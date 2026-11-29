using System.Net.Http.Json;
using TodoMauiApp.Models;

namespace TodoMauiApp.Services;

public sealed class TodoApiService
{
    private readonly HttpClient _httpClient;

    public TodoApiService(HttpClient httpClient)
    {
        var host = DeviceInfo.Platform == DevicePlatform.Android ? "10.0.2.2" : "localhost";
        httpClient.BaseAddress = new Uri($"http://{host}:5050/");
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<TodoItem>> GetTasksAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<List<TodoItem>>("tasks", cancellationToken)
                ?? throw new InvalidOperationException("The API returned an empty response.");
        }
        catch (HttpRequestException exception)
        {
            throw new InvalidOperationException(
                "Could not connect to the Todo API. Check that it is running at http://localhost:5050.",
                exception);
        }
    }

    public async Task<TodoItem> CreateTaskAsync(TodoItem task, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.PostAsJsonAsync("tasks", task, cancellationToken);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<TodoItem>(cancellationToken)
                ?? throw new InvalidOperationException("The API returned an empty response.");
        }
        catch (HttpRequestException exception)
        {
            throw new InvalidOperationException("Could not save the task because the Todo API is unavailable.", exception);
        }
    }

    public async Task UpdateTaskAsync(TodoItem task, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.PutAsJsonAsync($"tasks/{task.Id}", task, cancellationToken);
            response.EnsureSuccessStatusCode();
        }
        catch (HttpRequestException exception)
        {
            throw new InvalidOperationException("Could not update the task because the Todo API is unavailable.", exception);
        }
    }

    public async Task DeleteTaskAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.DeleteAsync($"tasks/{id}", cancellationToken);
            response.EnsureSuccessStatusCode();
        }
        catch (HttpRequestException exception)
        {
            throw new InvalidOperationException("Could not delete the task because the Todo API is unavailable.", exception);
        }
    }
}
