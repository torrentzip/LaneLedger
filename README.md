# Lane Ledger

Lane Ledger is a console application for running a bowling league. It keeps track of teams, bowlers, and weekly scores, works out averages and handicaps, and prints standings and reports. Everything is saved in a SQLite database, so the data is still there the next time the program runs.

## Demo Video

[Lane Ledger demo on YouTube](PASTE_YOUTUBE_LINK_HERE)

## Features

- Add, view, rename, and delete teams
- Add, edit, move, and delete bowlers (Regular or Substitute)
- Enter, view, correct, and delete weekly scores (3 games per week, 0 to 300 pins)
- Automatic average, high game, high series, and handicap for every bowler
- Team totals and league standings ranked by total pins
- Bowler, team, and full league reports
- Input checking on every prompt and confirmation before anything is deleted
- Data saved in SQLite, with deletes cascading from team to bowlers to scores

## Handicap Rules

- Regular bowler: 90 percent of (200 minus the current average), rounded down, minimum 0
- Substitute bowler: 80 percent of (200 minus the starting average), minimum 0

## How the Code Is Organized

| File | What it does |
|------|--------------|
| `Program.cs` | Entry point. Opens the database, loads the league, starts the menu |
| `MenuManager.cs` | All console input and output, menus, and input checking |
| `LeagueDatabase.cs` | All SQLite code (tables, add/update/delete, loading the league) |
| `League.cs` | The league. Holds the teams and builds the standings |
| `Team.cs` | A team. Holds bowlers and works out team totals |
| `Bowler.cs` | Abstract base class. Holds scores and does average, high game, and high series |
| `RegularBowler.cs` / `SubstituteBowler.cs` | Child classes with their own handicap rules |
| `Score.cs` | One game score for one bowler in one week |
| `IReportable.cs` | Interface for anything that can print a report |

Object-oriented ideas used: inheritance, abstract classes, interfaces, polymorphism, composition (League has Teams, Teams have Bowlers, Bowlers have Scores), constructors, and access specifiers.

The design document and UML diagram are in the `docs` folder.

## How to Run

You need the .NET SDK (the project targets .NET 6.0).

```
dotnet add package System.Data.SQLite --version 1.0.116
dotnet run
```

The first run creates `LaneLedger.db` in the project folder and fills it with a small set of sample teams and bowlers.

---

## Project Summary

# Project Name: Lane Ledger

## Project Description
Lane Ledger is a C# console application for managing a bowling league. Users can manage teams, bowlers, and weekly scores, and view averages, handicaps, standings, and reports. The data is stored in a SQLite database. The project was built to show object-oriented design, database integration, and version control with GitHub.

## Project Tasks
- **Task 1: Write the project proposal**
  - Choose an application idea and describe its purpose and requirements
- **Task 2: Design the application**
  - Plan the classes, relationships, and database tables
  - Create a UML class diagram and a CRUD table
- **Task 3: Implement the classes**
  - Build the League, Team, Bowler, RegularBowler, SubstituteBowler, and Score classes
  - Build the menu system with input checking
- **Task 4: Add database support**
  - Create the Teams, Bowlers, and Scores tables in SQLite
  - Save every change and load the league when the program starts
- **Task 5: Test the application**
  - Test menus, bad input, duplicate scores, and cascade deletes
  - Fix issues found during testing
- **Task 6: Document and submit**
  - Write the README and record a demo video
  - Commit the project to GitHub and tag each phase

## Project Skills Learned
- Object-oriented design in C# (inheritance, abstraction, interfaces, polymorphism, composition)
- Designing a relational database with primary keys, foreign keys, and cascade deletes
- Using SQLite from C# with parameterized queries
- Input validation and error handling in a console application
- Version control with Git and GitHub (commits, tags, collaborators)
- Writing design and project documentation

## Language Used
- **C# (.NET 6.0)**: Chosen for its strong object-oriented features and good support for working with databases.
- **SQLite**: A simple file-based database that needs no separate server.

## Development Process Used
- **Phased, iterative development**: The project was built in phases (proposal, design, class implementation, database support, final testing and documentation), with each phase tagged in GitHub.

## Link to Project
[Lane Ledger Repository](https://github.com/YOUR_USERNAME/LaneLedger)
