namespace HighwayToDone.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; }
    public PriorityLevel  Priority { get; set; }
    public string Category { get; set; }
    public string Note { get; set; }
    public DateOnly? DueDate { get; set; }
    public bool IsCompleted { get; set; }
    public int? ConcertId { get; set; }

    public TaskItem(
        int id,
        string title,
        PriorityLevel priority,
        string category,
        string note = "",
        DateOnly? dueDate = null,
        bool isCompleted = false,
        int? concertId = null)
    {
        Id = id;
        Title = title;
        Priority = priority;
        Category = category;
        Note = note;
        DueDate = dueDate;
        IsCompleted = isCompleted;
        ConcertId = concertId;
    }
}