namespace HabitGarden.Models;

// Everything a plant card needs to be drawn
public class HabitCard
{
    public Habit Habit { get; set; } = new();
    public int Streak { get; set; }
    public int Longest { get; set; }
    public bool DoneToday { get; set; }
    public int DaysSince { get; set; }
    public string Status { get; set; } = "";
    public string StageName { get; set; } = "";
    public string Emoji { get; set; } = "🌱";
    public string CssClass { get; set; } = "healthy";
    public HashSet<DateOnly> DoneDays { get; set; } = new();
}

public class DayCount
{
    public string Label { get; set; } = "";
    public int Count { get; set; }
}
