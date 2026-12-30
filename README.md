# Expense Tracker

A console app for tracking income and expenses.

## Features
- Add a new entry, which consists of:
    - type of transaction (income or expense)
    - category
    - amount
    - description
    - date (set automatically)
- Review and correct values before saving
- Show all entries (with IDs)
- Remove an entry by ID
- Show balance
- Monthly summary of expenses grouped by category
- Data is saved to a JSON file after every change

## Tech stack
- C#
- [.NET 11.0 SDK](https://dotnet.microsoft.com/download)
- LINQ
- `System.Text.Json`
- xUnit

## How to run
Requires the [.NET 11.0 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/XD3RF/expense-tracker.git
cd expense-tracker
dotnet run
```

## Tests
The business logic in `Tracker` is covered by unit tests written in xUnit.
A fake data store (`FakeDataStore`) is used instead of a real file, so the tests do not touch the disk.

```bash
dotnet test Tracker.Tests
```

## Project structure
- `Transaction` - a single income or expense entry
- `Tracker` - holds the list of entries and the main logic (add, remove, balance, summary)
- `IDataStore` - interface for saving and loading entries
- `DataStore` - implementation of `IDataStore`, saves and loads entries from a JSON file
- `Program.cs` - the console menu and user input
- `Tracker.Tests` - unit tests
    - `FakeDataStore` - in-memory implementation of `IDataStore` used in tests

## Roadmap
- Web API with ASP.NET Core and SQLite