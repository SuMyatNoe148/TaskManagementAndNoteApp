# Task Management & Note Application

A desktop-based Task Management and Note application built with **C# WinForms**, **.NET 8**, **Entity Framework Core**, and **SQL Server**.

This application helps users efficiently manage daily tasks by allowing them to create, update, delete, and track tasks with deadlines through a simple and user-friendly interface.

---

# Project Overview
Task Management & Note App is a Windows desktop application designed to organize personal tasks and improve productivity.

Users can:
- Create new tasks
- View all tasks
- Update task information
- Delete tasks
- Manage task descriptions
- Track task due dates

The project is developed using Clean Architecture principles to achieve better separation of concerns, maintainability, and scalability.



#  Features

## Task Management

- Create new tasks
- Edit existing tasks
- Delete tasks
- View task lists
- Search and manage task information
- Set and track due dates
- Store task descriptions

## User Interface

- Windows Forms desktop application
- User-friendly interface
- DataGridView for displaying task records
- Separate forms for creating and editing tasks

##  Database Management

- SQL Server database integration
- Entity Framework Core ORM
- Code First Migration
- Repository Pattern implementation

# Project Architecture

The application follows **Clean Architecture** with a layered structure:


TaskManagement_NoteApp
│
├── TaskManagement_NoteApp.Domain
│ │
│ ├── Entities
│ └── Interfaces
│
├── TaskManagement_NoteApp.Application
│ │
│ └── Services
│
├── TaskManagement_NoteApp.Infrastructure
│ │
│ ├── Data
│ └── Repositories
│
└── TaskManagement_NoteApp.Forms
│
├── MainForm
├── TaskForm
└── UI Components


---

#  Layer Responsibilities

## Domain Layer

The core business layer of the application.

Responsibilities:
- Contains business entities
- Defines repository interfaces
- Contains business rules
- Does not depend on external technologies

## Application Layer

Handles application-level logic.

Responsibilities:
- Processes user requests
- Coordinates business operations
- Connects UI actions with domain logic


## Infrastructure Layer

Responsible for external communication.

Responsibilities:
- Database connection
- Entity Framework Core configuration
- Repository implementations
- Data access operations

## Presentation Layer

The user interface layer.

Responsibilities:
- Windows Forms design
- User interaction handling
- Displaying task information

# Technologies Used

Programming Language
- C#

Framework
- .NET 8
- Windows Forms

Database
- SQL Server

ORM
- Entity Framework Core

Design Pattern
- Clean Architecture
- Repository Pattern
- Dependency Injection

Development Tools
- Visual Studio
- Git & GitHub


#  Database Configuration

## Connection String

Update your database connection in:
appsettings.json

Example:
json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=TaskManagementDB;Trusted_Connection=True;TrustServerCertificate=True"
  }
}

Database Migration

Open Package Manager Console and run:
Add-Migration InitialCreate
Then update database:

Update-Database
How to Run The Project
1. Clone Repository
git clone <your-github-repository-url>
2. Open Solution

Open:
TaskManagement_NoteApp.sln
3. Restore Packages
Restore all required NuGet packages.

4. Configure Database
Update SQL Server connection string.

5. Apply Migration

Run:
Update-Database

6. Run Application

Build and start the application.

Project Goals

This project was created to practice and demonstrate:

Desktop application development using C#
Windows Forms development
CRUD operations
Database integration with Entity Framework Core
Clean Architecture implementation
Repository Pattern
Software project organization

Future Improvements

Possible future enhancements:
User authentication and authorization
Task categories
Task priority levels
Task status tracking
Notifications and reminders
Export reports to PDF
Dashboard with statistics

Author
Su Myat Noe
