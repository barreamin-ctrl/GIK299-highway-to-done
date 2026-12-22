using HighwayToDone.Models;
using HighwayToDone.Persistence;

namespace HighwayToDone.Services;

public class TaskService
{
    private readonly CsvStorage _storage;
    private readonly List<TaskItem> _tasks;

    public TaskService(CsvStorage storage, out List<string> warnings)
    {
        _storage = storage;
        _tasks = _storage.LoadTasks(out warnings);
    }

    public List<TaskItem> GetAllTasks(bool includeCompleted = false)
    {
        List<TaskItem> results = new List<TaskItem>();

        foreach (TaskItem task in _tasks)
        {
            if (includeCompleted || !task.IsCompleted)
            {
                results.Add(task);
            }
        }

        return results;
    }

    public TaskItem? GetById(int id)
    {
        foreach (TaskItem task in _tasks)
        {
            if (task.Id == id)
            {
                return task;
            }
        }

        return null;
    }

    public TaskItem AddTask(
        string title,
        PriorityLevel priority,
        string category,
        string note = "",
        DateOnly? dueDate = null,
        int? concertId = null)
    {
        int nextId = 1;
        foreach (TaskItem t in _tasks)
        {
            if (t.Id >= nextId)
            {
                nextId = t.Id + 1;
            }
        }

        TaskItem task = new TaskItem(
            nextId,
            title.Trim(),
            priority,
            category.Trim(),
            note.Trim(),
            dueDate,
            false,
            concertId);

        _tasks.Add(task);
        _storage.SaveTasks(_tasks);
        return task;
    }

    public bool UpdateTask(
        int id,
        string newTitle,
        PriorityLevel newPriority,
        string newCategory,
        string newNote,
        DateOnly? newDueDate,
        int? newConcertId)
    {
        TaskItem? task = GetById(id);
        if (task == null)
        {
            return false;
        }

        task.Title = newTitle.Trim();
        task.Priority = newPriority;
        task.Category = newCategory.Trim();
        task.Note = newNote.Trim();
        task.DueDate = newDueDate;
        task.ConcertId = newConcertId;

        _storage.SaveTasks(_tasks);
        return true;
    }

    public bool DeleteTask(int id)
    {
        TaskItem? task = GetById(id);
        if (task == null)
        {
            return false;
        }

        _tasks.Remove(task);
        _storage.SaveTasks(_tasks);
        return true;
    }

    public bool ToggleCompleted(int id)
    {
        TaskItem? task = GetById(id);
        if (task == null)
        {
            return false;
        }

        task.IsCompleted = !task.IsCompleted;
        _storage.SaveTasks(_tasks);
        return true;
    }

    public List<TaskItem> SortByPriority(bool includeCompleted = false)
    {
        return GetAllTasks(includeCompleted)
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate ?? DateOnly.MaxValue)
            .ToList();
    }

    public List<TaskItem> SortByDueDate(bool includeCompleted = false)
    {
        return GetAllTasks(includeCompleted)
            .OrderBy(t => t.DueDate ?? DateOnly.MaxValue)
            .ThenByDescending(t => t.Priority)
            .ToList();
    }

    public List<TaskItem> Search(string keyword, bool includeCompleted = false)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return GetAllTasks(includeCompleted);
        }

        string lowerKeyword = keyword.Trim().ToLower();
        List<TaskItem> results = new List<TaskItem>();

        foreach (TaskItem task in GetAllTasks(includeCompleted))
        {
            if (task.Title.ToLower().Contains(lowerKeyword) ||
                task.Category.ToLower().Contains(lowerKeyword) ||
                task.Note.ToLower().Contains(lowerKeyword))
            {
                results.Add(task);
            }
        }

        return results;
    }

    public List<TaskItem> FilterByCategory(string category, bool includeCompleted = false)
    {
        string lowerCategory = category.Trim().ToLower();
        List<TaskItem> results = new List<TaskItem>();

        foreach (TaskItem task in GetAllTasks(includeCompleted))
        {
            if (task.Category.ToLower() == lowerCategory)
            {
                results.Add(task);
            }
        }

        return results;
    }

    public List<TaskItem> GetDueSoon(int daysAhead = 7)
    {
        DateOnly limit = DateOnly.FromDateTime(DateTime.Today).AddDays(daysAhead);
        List<TaskItem> results = new List<TaskItem>();

        foreach (TaskItem task in _tasks)
        {
            if (!task.IsCompleted && task.DueDate.HasValue && task.DueDate.Value <= limit)
            {
                results.Add(task);
            }
        }

        return results.OrderBy(t => t.DueDate).ToList();
    }

    public List<TaskItem> GetByConcertId(int concertId, bool includeCompleted = true)
    {
        List<TaskItem> results = new List<TaskItem>();

        foreach (TaskItem task in GetAllTasks(includeCompleted))
        {
            if (task.ConcertId == concertId)
            {
                results.Add(task);
            }
        }

        return results;
    }
}