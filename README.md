# Expense Tracker
A console app for tracking incomes and expenses.


## Features
- Add new entry, which consists of:
    - type of transaction
    - category
    - amount
    - description
    - date (set automatically)
- Review and correct values before saving
- Show all entries (with IDs)
- Remove an entry by ID
- Show balance
- Monthly summary of expenses grouped by category
- Data is saved to a JSON file on exit

## Tech stack
- C#
- .NET
- LINQ
- `System.Text.Json`

## How to run
Requires the [.NET 11.0 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/XD3RF/expense-tracker.git
cd expense-tracker
dotnet run
```

## Project structure
- `Transaction` - a single income or expense entry
- `Tracker` - holds the list of entries and the main logic (add, remove, balance, summary)
- `DataStore` - saves and loads entries from a JSON file
- `Program.cs` - the console menu and user input

## Roadmap
- tests in xUnit
- Web API with ASP.NET Core and SQLite
- save after every change