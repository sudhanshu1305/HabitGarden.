# 🌱 HabitGarden – Smart Habit Tracker

**Grow Better Habits, One Day at a Time.**

HabitGarden is a web-based habit tracking application developed using **ASP.NET Core MVC and C#**. It helps users build consistent daily habits by turning habit tracking into a gardening experience.

Each habit is represented as a plant that grows when users complete their daily activities. The application tracks progress, daily streaks and weekly statistics.

## ✨ Features

- **My Garden Dashboard:** View and manage all your habits in one place.
- **Create New Habits:** Add habits you want to develop.
- **Daily Habit Tracking:** Water your plants to mark habits as completed.
- **Plant Growth System:** Watch plants grow through different stages based on your consistency.
- **Habit Details:** View individual habit progress and a 28-day calendar.
- **Weekly Statistics:** View your weekly habit activity through a bar chart.
- **Progress Tracking:** Monitor streaks and identify missed days.

## 🌿 Plant Growth System

| Streak | Growth Stage |
|---|---|
| 0 days | 🌰 Seed |
| 1–3 days | 🌱 Sprout |
| 4–9 days | 🪴 Young Plant |
| 10–20 days | 🌸 Bloom |
| 21+ days | 🌳 Tree |

Plants also show wilting and withering states when habits are missed.

## 🛠️ Technologies Used

- **Programming Language:** C#
- **Framework:** ASP.NET Core MVC
- **Frontend:** HTML, CSS, Razor Views
- **Database:** SQLite
- **ORM:** Entity Framework Core
- **Development Environment:** Visual Studio Code / GitHub Codespaces

## 📂 Project Structure

```text
HabitGarden/
│
├── Controllers/
│   └── HabitsController.cs
│
├── Data/
│   └── AppDbContext.cs
│
├── Models/
│   ├── Habit.cs
│   └── ViewModels.cs
│
├── Services/
│   └── HabitService.cs
│
├── Views/
│   ├── Habits/
│   └── Shared/
│
├── wwwroot/
│   └── css/
│
├── Program.cs
└── HabitGarden.csproj
```

## ⚙️ How to Run the Project

### Prerequisites
- .NET 8 SDK or compatible newer SDK
- Visual Studio Code
- C# Dev Kit extension (recommended)

### Installation

1. Clone the repository:

```bash
git clone https://github.com/YOUR-USERNAME/HabitGarden.git
```

2. Open the project folder:

```bash
cd HabitGarden
```

3. Restore dependencies:

```bash
dotnet restore
```

4. Run the application:

```bash
dotnet run
```

5. Open the local URL displayed in the terminal.

For GitHub Codespaces, use:

```bash
dotnet run --urls http://0.0.0.0:5000
```

The SQLite database (`habitgarden.db`) is created automatically when the application starts for the first time.

## 🧠 Concepts Implemented

- Model-View-Controller (MVC) Architecture
- Object-Oriented Programming in C#
- Entity Framework Core
- SQLite Database Integration
- Dependency Injection
- Razor Views and Tag Helpers
- Routing and Form Handling
- Habit Streak and Growth Logic

## 🎯 Project Objective

The main objective of HabitGarden is to encourage users to develop positive daily habits through a simple and interactive tracking system. It combines habit management with a plant growth concept to make consistency more engaging.

## 👨‍💻 Author

**Sudhanshu Funde**

MCA Student | Aspiring Data & IT Professional

---

⭐ If you find this project useful, consider giving the repository a star.
