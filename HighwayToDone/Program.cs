using System.Globalization;
using HighwayToDone.Models;
using HighwayToDone.Persistence;
using HighwayToDone.Services;

var storage = new CsvStorage();

var concertService = new ConcertService(storage, out List<string> concertWarnings);
var taskService = new TaskService(storage, out List<string> taskWarnings);

PrintWarnings(concertWarnings);
PrintWarnings(taskWarnings);

bool running = true;
while (running)
{
    Console.WriteLine();
    Console.WriteLine("=== HighwayToDone ===");
    Console.WriteLine("1. Visa alla konserter");
    Console.WriteLine("2. Sök konserter");
    Console.WriteLine("3. Visa konserter på datum & krockar");
    Console.WriteLine("4. Lägg till konsert (endast i minnet)");
    Console.WriteLine("5. Visa uppgifter");
    Console.WriteLine("6. Lägg till uppgift");
    Console.WriteLine("7. Uppdatera uppgift");
    Console.WriteLine("8. Växla klar/ej klar");
    Console.WriteLine("9. Ta bort uppgift");
    Console.WriteLine("10. Filtrera / sortera uppgifter");
    Console.WriteLine("0. Avsluta");
    Console.Write("Val: ");

    string? choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1": ShowConcerts(concertService.GetAllConcerts()); break;
        case "2": SearchConcertsMenu(concertService); break;
        case "3": ShowConcertsByDateMenu(concertService); break;
        case "4": AddConcertMenu(concertService); break;
        case "5": ShowTasksMenu(taskService); break;
        case "6": AddTaskMenu(taskService, concertService); break;
        case "7": UpdateTaskMenu(taskService, concertService); break;
        case "8": ToggleTaskMenu(taskService); break;
        case "9": DeleteTaskMenu(taskService); break;
        case "10": FilterAndSortTasksMenu(taskService); break;
        case "0": running = false; break;
        default: Console.WriteLine("Ogiltigt val."); break;
    }
}

static void PrintWarnings(List<string> warnings)
{
    foreach (string warning in warnings)
    {
        Console.WriteLine($"[Varning] {warning}");
    }
}

static int? ReadOptionalConcertId(ConcertService concertService)
{
    Console.Write("Konsert-ID (eller tom): ");
    string input = Console.ReadLine()?.Trim() ?? "";
    if (string.IsNullOrEmpty(input)) return null;

    if (!int.TryParse(input, out int concertId))
    {
        Console.WriteLine("Ogiltigt konsert-ID, lämnar tomt.");
        return null;
    }

    if (concertService.GetById(concertId) is null)
    {
        Console.WriteLine($"Varning: Konsert #{concertId} finns inte i listan.");
    }

    return concertId;
}

static int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int value))
            return value;
        Console.WriteLine("Skriv ett heltal.");
    }
}

static bool ReadYesNo(string prompt)
{
    Console.Write(prompt);
    string input = Console.ReadLine()?.Trim().ToLowerInvariant() ?? "";
    return input is "j" or "ja" or "y" or "yes";
}

static PriorityLevel ReadPriority()
{
    Console.Write("Prioritet (Low/Medium/High): ");
    string input = Console.ReadLine()?.Trim() ?? "";
    return Enum.TryParse<PriorityLevel>(input, true, out PriorityLevel prio) ? prio : PriorityLevel.Medium;
}

static DateOnly? ReadOptionalDate(string prompt)
{
    Console.Write(prompt);
    string input = Console.ReadLine()?.Trim() ?? "";
    if (string.IsNullOrEmpty(input)) return null;
    return DateOnly.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly d) ? d : null;
}

static void ShowConcerts(List<Concert> concerts)
{
    if (concerts.Count == 0)
    {
        Console.WriteLine("Inga konserter hittades.");
        return;
    }

    foreach (Concert c in concerts)
    {
        Console.WriteLine($"#{c.Id} | {c.Date:yyyy-MM-dd} {c.Time:HH\\:mm} | {c.Band} - {c.Venue} ({c.City}) | {c.Price}");
    }
}

static void SearchConcertsMenu(ConcertService concertService)
{
    Console.Write("Sökord: ");
    string keyword = Console.ReadLine() ?? "";
    ShowConcerts(concertService.Search(keyword));
}

static void ShowConcertsByDateMenu(ConcertService concertService)
{
    DateOnly? date = ReadOptionalDate("Datum (yyyy-MM-dd): ");
    if (date is null)
    {
        Console.WriteLine("Ogiltigt datum.");
        return;
    }

    Console.WriteLine("Konserter på datumet:");
    ShowConcerts(concertService.GetByDate(date.Value));

    if (concertService.HasDateConflict(date.Value))
    {
        Console.WriteLine("Krockande konserter:");
        ShowConcerts(concertService.GetConflictingConcerts(date.Value));
    }
}

static void AddConcertMenu(ConcertService concertService)
{
    DateOnly? date = ReadOptionalDate("Datum (yyyy-MM-dd): ");
    if (date is null)
    {
        Console.WriteLine("Ogiltigt datum.");
        return;
    }

    Console.Write("Tid (HH:mm): ");
    string timeInput = Console.ReadLine()?.Trim() ?? "";
    if (!TimeOnly.TryParse(timeInput, out TimeOnly time))
    {
        Console.WriteLine("Ogiltig tid.");
        return;
    }

    Console.Write("Band: ");
    string band = Console.ReadLine() ?? "";
    Console.Write("Scen/Venue: ");
    string venue = Console.ReadLine() ?? "";
    Console.Write("Stad: ");
    string city = Console.ReadLine() ?? "";
    Console.Write("Pris: ");
    string price = Console.ReadLine() ?? "";

    Concert created = concertService.AddConcert(date.Value, time, band, venue, city, price);
    Console.WriteLine($"Tillagd i minnet: #{created.Id} {created.Band}");
}

static void ShowTasksMenu(TaskService taskService)
{
    bool includeCompleted = ReadYesNo("Visa även klara uppgifter? (j/n): ");
    ShowTasks(taskService.GetAllTasks(includeCompleted));
}

static void ShowTasks(List<TaskItem> tasks)
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("Inga uppgifter hittades.");
        return;
    }

    foreach (TaskItem t in tasks)
    {
        string status = t.IsCompleted ? "[X]" : "[ ]";
        string due = t.DueDate?.ToString("yyyy-MM-dd") ?? "-";
        string concert = t.ConcertId.HasValue ? $"Konsert #{t.ConcertId}" : "Ingen konsert";
        Console.WriteLine($"{status} #{t.Id} | {t.Title} | Prio: {t.Priority} | Kategori: {t.Category} | Deadline: {due} | {concert}");
    }
}

static void AddTaskMenu(TaskService taskService, ConcertService concertService)
{
    Console.Write("Titel: ");
    string title = Console.ReadLine() ?? "";
    PriorityLevel priority = ReadPriority();
    Console.Write("Kategori: ");
    string category = Console.ReadLine() ?? "";
    Console.Write("Anteckning (valfritt): ");
    string note = Console.ReadLine() ?? "";
    DateOnly? dueDate = ReadOptionalDate("Deadline (yyyy-MM-dd, eller tom): ");
    int? concertId = ReadOptionalConcertId(concertService);

    TaskItem created = taskService.AddTask(title, priority, category, note, dueDate, concertId);
    Console.WriteLine($"Uppgift sparad: #{created.Id} {created.Title}");
}

static void UpdateTaskMenu(TaskService taskService, ConcertService concertService)
{
    int id = ReadInt("Uppgiftens ID: ");
    TaskItem? existing = taskService.GetById(id);
    if (existing is null)
    {
        Console.WriteLine("Hittade ingen uppgift med det ID:t.");
        return;
    }

    Console.Write($"Ny titel ({existing.Title}): ");
    string titleInput = Console.ReadLine() ?? "";
    string title = string.IsNullOrWhiteSpace(titleInput) ? existing.Title : titleInput;

    PriorityLevel priority = ReadPriority();

    Console.Write($"Ny kategori ({existing.Category}): ");
    string categoryInput = Console.ReadLine() ?? "";
    string category = string.IsNullOrWhiteSpace(categoryInput) ? existing.Category : categoryInput;

    Console.Write($"Ny anteckning ({existing.Note}): ");
    string noteInput = Console.ReadLine() ?? "";
    string note = string.IsNullOrWhiteSpace(noteInput) ? existing.Note : noteInput;

    DateOnly? dueDate = ReadOptionalDate("Ny deadline (yyyy-MM-dd, eller tom): ");
    int? concertId = ReadOptionalConcertId(concertService);

    bool ok = taskService.UpdateTask(id, title, priority, category, note, dueDate, concertId);
    Console.WriteLine(ok ? "Uppgiften uppdaterades och sparades." : "Kunde inte uppdatera uppgiften.");
}

static void ToggleTaskMenu(TaskService taskService)
{
    int id = ReadInt("Uppgiftens ID: ");
    bool ok = taskService.ToggleCompleted(id);
    Console.WriteLine(ok ? "Status växlad och sparad." : "Hittade ingen uppgift med det ID:t.");
}

static void DeleteTaskMenu(TaskService taskService)
{
    int id = ReadInt("Uppgiftens ID att ta bort: ");
    bool ok = taskService.DeleteTask(id);
    Console.WriteLine(ok ? "Uppgift borttagen och sparad." : "Hittade ingen uppgift med det ID:t.");
}

static void FilterAndSortTasksMenu(TaskService taskService)
{
    bool includeCompleted = ReadYesNo("Inkludera klara uppgifter? (j/n): ");

    Console.WriteLine("a) Sortera på prioritet");
    Console.WriteLine("b) Sortera på deadline");
    Console.WriteLine("c) Sök");
    Console.WriteLine("d) Filtrera på kategori");
    Console.WriteLine("e) Snart förfallna (GetDueSoon)");
    Console.WriteLine("f) Kopplade till konsert-ID");
    Console.Write("Val: ");

    switch (Console.ReadLine()?.Trim().ToLowerInvariant())
    {
        case "a":
            ShowTasks(taskService.SortByPriority(includeCompleted));
            break;
        case "b":
            ShowTasks(taskService.SortByDueDate(includeCompleted));
            break;
        case "c":
            Console.Write("Sökord: ");
            ShowTasks(taskService.Search(Console.ReadLine() ?? "", includeCompleted));
            break;
        case "d":
            Console.Write("Kategori: ");
            ShowTasks(taskService.FilterByCategory(Console.ReadLine() ?? "", includeCompleted));
            break;
        case "e":
            int days = ReadInt("Antal dagar framåt (t.ex. 7): ");
            ShowTasks(taskService.GetDueSoon(days));
            break;
        case "f":
            int concertId = ReadInt("Konsert-ID: ");
            ShowTasks(taskService.GetByConcertId(concertId, includeCompleted));
            break;
        default:
            Console.WriteLine("Ogiltigt val.");
            break;
    }
}
