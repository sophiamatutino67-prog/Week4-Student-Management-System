# Week 4 – Student Management System

A C# Windows Forms CRUD Application using SQL Server LocalDB.

## Prerequisites
- Visual Studio
- .NET SDK compatible with the project
- SQL Server LocalDB
- Microsoft.Data.SqlClient NuGet package

## Database Setup
1. Open SQL Server Management tools or Visual Studio SQL Server Object Explorer.
2. Connect to `(localdb)\MSSQLLocalDB`.
3. Execute the provided `Matutino_SophiaAngela_Week4_Setup.sql` script.
4. The script creates the `Week4DB` database and `Students` table.

## Features
- Add Student
- View Students
- Update Student
- Delete Student
- Input validation
- Parameterized SQL queries

## How to Run
1. Clone or download this repository.
2. Open `Week3_Prototype.slnx` in Visual Studio.
3. Restore the NuGet packages.
4. Make sure SQL Server LocalDB is installed.
5. Set up the database using the provided SQL script.
6. Build and run the application.

**Note:** This project uses Windows Authentication with SQL Server LocalDB.

### Release Notes v1.0.0.1 - Verified ClickOnce deployment and automatic form reset.
