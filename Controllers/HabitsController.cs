using HabitGarden.Data;
using HabitGarden.Models;
using HabitGarden.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HabitGarden.Controllers;

public class HabitsController : Controller
{
    private readonly AppDbContext _db;
    private readonly HabitService _service;

    public HabitsController(AppDbContext db, HabitService service)
    {
        _db = db;
        _service = service;
    }

    // Garden dashboard
    public async Task<IActionResult> Index()
    {
        var habits = await _db.Habits.Include(h => h.Logs).OrderBy(h => h.Id).ToListAsync();
        var cards = habits.Select(h => _service.Build(h)).ToList();
        return View(cards);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string? name, string? plant)
    {
        name = (name ?? "").Trim();
        if (name.Length == 0 || name.Length > 60)
        {
            ViewBag.Error = "Give your habit a name of 1 to 60 characters.";
            ViewBag.Name = name;
            return View();
        }
        if (plant == null || !HabitService.Blooms.ContainsKey(plant)) plant = "Rose";

        _db.Habits.Add(new Habit { Name = name, Plant = plant, CreatedOn = HabitService.Today });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int id)
    {
        var habit = await _db.Habits.Include(h => h.Logs).FirstOrDefaultAsync(h => h.Id == id);
        if (habit == null) return NotFound();

        var today = HabitService.Today;
        if (!habit.Logs.Any(l => l.Date == today))
        {
            habit.Logs.Add(new HabitLog { Date = today });
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var habit = await _db.Habits.Include(h => h.Logs).FirstOrDefaultAsync(h => h.Id == id);
        if (habit == null) return NotFound();
        return View(_service.Build(habit));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var habit = await _db.Habits.Include(h => h.Logs).FirstOrDefaultAsync(h => h.Id == id);
        if (habit != null)
        {
            _db.Habits.Remove(habit);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    // Last 7 days: how many habits were watered each day
    public async Task<IActionResult> Stats()
    {
        var habits = await _db.Habits.Include(h => h.Logs).ToListAsync();
        var today = HabitService.Today;

        var days = Enumerable.Range(0, 7)
            .Select(i => today.AddDays(-(6 - i)))
            .Select(d => new DayCount
            {
                Label = d.ToString("ddd"),
                Count = habits.Count(h => h.Logs.Any(l => l.Date == d))
            })
            .ToList();

        ViewBag.Total = habits.Count;
        return View(days);
    }
}
