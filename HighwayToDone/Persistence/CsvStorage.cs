using System.Globalization;
using HighwayToDone.Models;

namespace HighwayToDone.Persistence;

public class CsvStorage
{
    private readonly string _dataDirectory;
    private readonly string _calendarPath;
    private readonly string _tasksPath;
    
    public CsvStorage(string? dataDirectory = null)
        {
        _dataDirectory = dataDirectory ?? Path.Combine(AppContext.BaseDirectory, "data");
        _calendarPath = Path.Combine(_dataDirectory, "rock_calendar.csv");
        _tasksPath = Path.Combine(_dataDirectory, "tasks.csv");
        }
 
public List<Concert> LoadConcerts(out List<string> warnings)
{
    warnings = new List<string>();
    Directory.CreateDirectory(_dataDirectory);
    
    if (!File.Exists(_calendarPath))
    {
        warnings.Add($"Hittade inte {_calendarPath}.");
        return new List<Concert>();
    }

    var concerts = new List<Concert>();
    var lines = File.ReadAllLines(_calendarPath);

    for (int i = 0; i < lines.Length; i++)
    {
        string line = lines [i].Trim();
        if (string.IsNullOrWhiteSpace(line)) continue;
        if (i == 0 && line.StartsWith("Id;", StringComparison.OrdinalIgnoreCase)) continue;

        string[] parts = line.Split(';');
        if (parts.Length < 7) continue;
        
        if (!int.TryParse(parts[0], out int id) ||
            !DateOnly.TryParseExact(parts[1], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date) ||
            !TimeOnly.TryParse(parts[2], out TimeOnly time) ||
            !decimal.TryParse(parts[6], NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price))
            continue;
        concerts.Add(new Concert(id, date, time, parts[3].Trim(), parts[4].Trim(), parts[5].Trim(), parts[6].Trim()));
        
    }
    return concerts;
}

public List<TaskItem> LoadTasks(out List<string> warnings)
{
    warnings = new List<string>();
    Directory.CreateDirectory(_dataDirectory);

    if (!File.Exists(_tasksPath))
    {
        File.WriteAllText(_tasksPath, "Id;Title;Priority;Category;Note;DueDate;IsCompleted;ConcertId\n");
        return new List<TaskItem>();
    }

    var tasks = new List<TaskItem>();
    var lines = File.ReadAllLines(_tasksPath);

    for (int i = 0; i < lines.Length; i++)
    {
        string line = lines[i].Trim();
        if (string.IsNullOrWhiteSpace(line)) continue;
        if (i == 0 && line.StartsWith("Id;", StringComparison.OrdinalIgnoreCase)) continue;

        string[] parts = line.Split(';');
        if (parts.Length < 8) continue;
        
        if (!int.TryParse(parts[0], out int id) ||
            !Enum.TryParse<PriorityLevel>(parts[2], true, out PriorityLevel priority) ||
            !bool.TryParse(parts[6], out bool isCompleted))
            continue;
            
        DateOnly? dueDate = DateOnly.TryParseExact(parts[5], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly d) ? d : null;
        int? concertId = int.TryParse(parts[7], out int c) ? c : null;
        
        tasks.Add(new TaskItem(id, parts[1].Trim(), priority, parts[3].Trim(), parts[4].Trim(), dueDate, isCompleted, concertId));
    }
    return tasks;
}
public void SaveTasks(IEnumerable<TaskItem> tasks)
{
    Directory.CreateDirectory(_dataDirectory);
    var lines = new List<string> { "Id;Title;Priority;Category;Note;DueDate;IsCompleted;ConcertId" };

    foreach (var task in tasks)
    {
        string due = task.DueDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "";
        string concert = task.ConcertId?.ToString(CultureInfo.InvariantCulture) ?? "";
        lines.Add(string.Join(';', task.Id, Clean(task.Title), task.Priority, Clean(task.Category), Clean(task.Note), due, task.IsCompleted, concert));
    }

    File.WriteAllLines(_tasksPath, lines);
}

private static string Clean(string s) => s.Replace(';', ',').Replace('\n', ' ').Replace('\r', ' ');
    }

