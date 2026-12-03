# Habit Garden (ASP.NET Core MVC, C#)

Every habit is a plant. Water it once a day and it grows (seed, sprout, young plant, bloom, tree).
Skip days and it wilts, then withers.

## Run it in VS Code

1. Install the **.NET 8 SDK** (or newer): https://dotnet.microsoft.com/download
2. In VS Code, install the **C# Dev Kit** extension.
3. Open this folder (`File > Open Folder > HabitGarden`).
4. Open a terminal (`Ctrl + ~`) and run:

       dotnet restore
       dotnet run

5. Open the URL printed in the terminal (for example http://localhost:5000) in your browser.

The SQLite database (`habitgarden.db`) is created automatically on first run.
To reset everything, stop the app and delete that file.

## Pages
- My garden (`/`): all plants, with a Water today button
- Plant a habit (`/Habits/Create`)
- Plant details (`/Habits/Details/1`): 28-day calendar, remove plant
- This week (`/Habits/Stats`): bar chart of habits watered per day

## Growth rules
- Streak 0 = seed, 1-3 = sprout, 4-9 = young plant, 10-20 = bloom, 21+ = tree
- Not watered for 2-3 days = wilting; 4+ days = withered

## AWT concepts used (useful for viva)
- ASP.NET Core **MVC**: Models, Views (Razor), Controllers
- **Entity Framework Core** with SQLite (code-first, one-to-many: Habit has many HabitLogs)
- **Dependency injection** (AppDbContext and HabitService are injected into the controller)
- **Razor** syntax and tag helpers (`asp-action`, `asp-route-id`)
- **Routing** (`{controller=Habits}/{action=Index}/{id?}`) and anti-forgery tokens on POST forms

## Project layout
- `Models/` Habit, HabitLog, view models
- `Data/AppDbContext.cs` database context
- `Services/HabitService.cs` streak, growth stage and wilting logic
- `Controllers/HabitsController.cs` all actions
- `Views/Habits/` Index, Create, Details, Stats
- `wwwroot/css/site.css` styling
