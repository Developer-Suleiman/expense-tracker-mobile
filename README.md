# Personal Expense Tracker

A cross-platform app for tracking your own income and spending. Each person has their own account, and everything is stored locally on the device in SQLite.

## Features

- Sign up and log in (passwords are hashed with PBKDF2, never stored as plain text)
- Add, edit and delete expenses and income with a name, amount, date and category
- Recurring entries (daily, weekly, monthly or yearly), with their monthly and yearly cost worked out for you
- Balance overview that turns red when you spend more than you earn
- Donut chart showing where your money goes by category

## Tech

- .NET MAUI (.NET 9), C#, XAML
- MVVM with the CommunityToolkit.Mvvm library
- SQLite through sqlite-net-pcl
- Custom chart drawn with MAUI Graphics

## Running it

Open `PersonalExpenseTracker.sln` in Visual Studio 2022 with the .NET MAUI workload installed, choose **Windows Machine** or an Android emulator, and press Run.

From the command line on Windows:

```
dotnet build -f net9.0-windows10.0.19041.0
```

## Project structure

```
Models/       User, Entries (income and expenses), CategorySummary
ViewModels/   MainViewModel: loads, adds, edits and deletes entries
Services/     Database access, password hashing, recurring-amount maths, dialogs
Views/        Login and sign-up pages, donut chart
Converters/   Colour for positive or negative balance
```
