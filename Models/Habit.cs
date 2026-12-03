namespace HabitGarden.Models;

public class Habit
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Plant { get; set; } = "Rose";
    public DateOnly CreatedOn { get; set; }
    public List<HabitLog> Logs { get; set; } = new();
}

public class HabitLog
{
    public int Id { get; set; }
    public int HabitId { get; set; }
    public Habit? Habit { get; set; }
    public DateOnly Date { get; set; }
}
