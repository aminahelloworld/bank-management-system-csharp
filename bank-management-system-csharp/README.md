# Bank Management System (C#, Windows Forms)

A desktop application for basic bank management, built in C# with Windows Forms as a university programming project at Vistula University (1st year).

## Features

- **Customer management**: add customers with personal details, a photo and a starting balance; browse saved customers one by one
- **Account operations**: deposit, withdraw (with insufficient-funds check) and move money from balance to savings
- **Staff management**: add staff members, browse saved staff and calculate salary from normal and overtime hours
- **Automatic ID generation**: unique customer IDs, staff IDs and account numbers, checked for duplicates
- **File storage**: customer and staff records are saved to and loaded from text files (`Customer.txt`, `Staff.txt`)
- **Input validation**: wrong or missing input is caught and reported to the user instead of crashing the app

## Technologies

- C# / .NET Framework 4.7.2
- Windows Forms
- Object-oriented programming: abstract base class `Person` inherited by `Customer` and `Staff`, encapsulation with properties
- File I/O with `FileStream`, `StreamWriter` and `StreamReader`

## Project structure

| File | Purpose |
|---|---|
| `Person.cs` | Abstract base class with shared personal data |
| `Customer.cs`, `Staff.cs` | Classes that inherit from `Person` |
| `CodeGenerator.cs` | Generates unique IDs and account numbers |
| `BankData.cs` | Shared in-memory lists of customers and staff |
| `Form1.cs` | Main menu |
| `AddCustomer.cs`, `ShowCustomer.cs` | Add and browse customers |
| `AccountControl.cs` | Deposit, withdraw and savings operations |
| `AddStaff.cs`, `ShowStaff.cs`, `StaffControl.cs` | Add, browse and pay staff |

## How to run

1. Open `BankManagement2.sln` in Visual Studio (Windows).
2. Press **Start** (F5).

## What I learned

- Designing classes with inheritance and encapsulation
- Building a multi-window desktop interface with Windows Forms
- Saving and loading data with files
- Handling user input errors with `try/catch`

## Possible improvements

- Replace text files with a database (e.g. SQL Server)
- Save account operations back to the file
- Finish the edit-customer screen
