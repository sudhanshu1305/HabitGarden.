using HabitGarden.Models;

namespace HabitGarden.Services;

public class HabitService
{
    // Plant types and the flower each one blooms into
    public static readonly Dictionary<string, string> Blooms = new()
    {
        ["Rose"] = "🌹",
        ["Tulip"] = "🌷",
        ["Sunflower"] = "🌻",
        ["Blossom"] = "🌸"
    };

    public static DateOnly Today => DateOnly.FromDateTime(DateTime.Now);

    public HabitCard Build(Habit habit)
    {
        var today = Today;
        var days = habit.Logs.Select(l => l.Date).ToHashSet();
        bool doneToday = days.Contains(today);

        // Current streak: count back from today (or yesterday if not watered yet)
        int streak = 0;
        var cursor = doneToday ? today : today.AddDays(-1);
        while (days.Contains(cursor))
        {
            streak++;
            cursor = cursor.AddDays(-1);
        }

        // Longest streak ever
        int longest = 0, run = 0;
        DateOnly? prev = null;
        foreach (var d in days.OrderBy(d => d))
        {
            run = prev.HasValue && d == prev.Value.AddDays(1) ? run + 1 : 1;
            longest = Math.Max(longest, run);
            prev = d;
        }

        // Days since the last watering (or since planting if never watered)
        int since = days.Count > 0
            ? today.DayNumber - days.Max().DayNumber
            : today.DayNumber - habit.CreatedOn.DayNumber;

        // Growth stage from streak
        var bloom = Blooms.TryGetValue(habit.Plant, out var b) ? b : "🌹";
        string stage, emoji;
        if (streak == 0) { stage = "Seed"; emoji = "🌱"; }
        else if (streak <= 3) { stage = "Sprout"; emoji = "🌿"; }
        else if (streak <= 9) { stage = "Young plant"; emoji = "🪴"; }
        else if (streak <= 20) { stage = "In bloom"; emoji = bloom; }
        else { stage = "Full tree"; emoji = "🌳"; }

        // Wilting overrides the stage
        string status, css;
        if (doneToday)
        {
            status = "Watered today";
            css = "healthy";
        }
        else if (since <= 1)
        {
            status = "Needs water today";
            css = "healthy";
        }
        else if (since <= 3)
        {
            status = $"Wilting, missed {since - 1} days";
            css = "wilting";
            emoji = "🥀";
            stage = "Wilting";
        }
        else
        {
            status = $"Withered, missed {since - 1} days";
            css = "withered";
            emoji = "🍂";
            stage = "Withered";
        }

        return new HabitCard
        {
            Habit = habit,
            Streak = streak,
            Longest = longest,
            DoneToday = doneToday,
            DaysSince = since,
            Status = status,
            StageName = stage,
            Emoji = emoji,
            CssClass = css,
            DoneDays = days
        };
    }
}
