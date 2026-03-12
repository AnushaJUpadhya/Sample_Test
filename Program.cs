using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

// Simple console task manager sample program

var tasks = new List<TaskItem>();
var nextId = 1;
await RunAsync();

async Task RunAsync()
{
    await LoadAsync();

    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("Task Manager");
        Console.WriteLine("1) List tasks");
        Console.WriteLine("2) Add task");
        Console.WriteLine("3) Toggle complete");
        Console.WriteLine("4) Remove task");
        Console.WriteLine("5) Save tasks");
        Console.WriteLine("6) Load tasks");
        Console.WriteLine("7) List task - Show more details");
        Console.WriteLine("0) Exit");
        Console.Write("Choose an option: ");

        var input = Console.ReadLine();
        Console.WriteLine();
        switch (input)
        {
            case "1":
                ListTasks();
                break;
            case "2":
                AddTask();
                break;
            case "3":
                ToggleTask();
                break;
            case "4":
                RemoveTask();
                break;
            case "5":
                await SaveAsync();
                break;
            case "6":
                await LoadAsync();
                break;
            case "7":
                ListTasks(); 
                break;
            case "0":
                Console.WriteLine("Goodbyeeeee!");
                return;
            default:
                Console.WriteLine("Unknown option.");
                break;
        }
    }
}

void ListTasks()
{
    if (!tasks.Any())
    {
        Console.WriteLine("No tasks.");
        return;
    }

    foreach (var t in tasks)
    {
        Console.WriteLine($"[{(t.Done ? 'x' : ' ')}] {t.Id}: {t.Title}");
    }
}

void AddTask()
{
    Console.Write("Task title: ");
    var title = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(title))
    {
        Console.WriteLine("Title cannot be empty.");
        return;
    }

    tasks.Add(new TaskItem { Id = nextId++, Title = title.Trim(), Done = false });
    Console.WriteLine("Added.");
}

void ToggleTask()
{
    Console.Write("Task id: ");
    if (!int.TryParse(Console.ReadLine(), out var id))
    {
        Console.WriteLine("Invalid id.");
        return;
    }

    var t = tasks.FirstOrDefault(x => x.Id == id);
    if (t == null)
    {
        Console.WriteLine("Task not found.");
        return;
    }

    t.Done = !t.Done;
    Console.WriteLine($"Task {t.Id} marked {(t.Done ? "done" : "not done")}.");
}

void RemoveTask()
{
    Console.Write("Task id: ");
    if (!int.TryParse(Console.ReadLine(), out var id))
    {
        Console.WriteLine("Invalid id.");
        return;
    }

    var removed = tasks.RemoveAll(x => x.Id == id) > 0;
    Console.WriteLine(removed ? "Removed." : "Task not found.");
}

async Task SaveAsync()
{
    var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
    await File.WriteAllTextAsync("tasks.json", json);
    Console.WriteLine("Saved to tasks.json");
}

async Task LoadAsync()
{
    if (!File.Exists("tasks.json"))
    {
        Console.WriteLine("No saved tasks found.");
        return;
    }

    try
    {
        var json = await File.ReadAllTextAsync("tasks.json");
        var loaded = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
        tasks.Clear();
        tasks.AddRange(loaded);
        nextId = tasks.Any() ? tasks.Max(t => t.Id) + 1 : 1;
        Console.WriteLine($"Loaded {tasks.Count} tasks.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Failed to load tasks: {ex.Message}");
    }
}

// Type declarations placed after top-level statements
class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool Done { get; set; }
}
