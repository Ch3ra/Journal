# Journal

A secure personal journaling desktop application developed using C#.NET MAUI.

## Features

- Daily journal writing (one entry per day)
- Secure PIN/password authentication
- Local SQLite database storage
- Create, Read, Update, Delete journal entries
- Clean and modern UI

## Technology Stack

- C# .NET 9
- MAUI (Multi-platform App UI)
- SQLite with Entity Framework Core
- MVVM Architecture

## Getting Started

### Prerequisites

- .NET 9 SDK
- Visual Studio 2022 or VS Code with C# extension

### Running the Application

```bash
cd JournalApp
dotnet run --framework net9.0-windows10.0.19041.0
```

## Project Structure

```
JournalApp/
├── Models/          → Data entities
├── Views/           → UI pages (XAML)
├── ViewModels/      → Business logic
├── Services/        → Database and security services
├── Data/            → Database context
└── Utilities/       → Helper classes
```

