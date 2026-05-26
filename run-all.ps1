# C# Utility Projects Collection

## 📦 8 Complete C# Console Applications

A comprehensive collection of C# console applications demonstrating various programming concepts.

## 🛠️ Projects Included

| # | Project | Description | Key Features |
|---|---------|-------------|--------------|
| 1 | **Calculator** | Advanced arithmetic calculator | Add, subtract, multiply, divide, power, square root |
| 2 | **Todo List** | Task management system | CRUD operations, search, completion tracking |
| 3 | **String Utilities** | String manipulation tools | Reverse, palindrome, word count, case conversion |
| 4 | **Array Utilities** | Array operations | Sorting, filtering, chunking, statistics |
| 5 | **File Manager** | File system operations | Create, read, write, delete, copy files |
| 6 | **Student Management** | Educational records system | CRUD, search, statistics, grade tracking |
| 7 | **Banking System** | Financial transaction system | Accounts, deposits, withdrawals, transfers |
| 8 | **Data Analyzer** | Statistical analysis tool | Mean, median, mode, correlation, outliers |

## 🚀 Quick Start

### Prerequisites
- .NET 8.0 SDK or later
- Visual Studio 2022 or VS Code with C# extensions

### Build All Projects
```bash
.\build-all.bat
cd 01-Calculator
dotnet build
dotnet run

Now let's create a PowerShell script to run all projects:

```powershell
# Create run-all.ps1 script
@'
# PowerShell script to run all C# projects
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Running All C# Projects" -ForegroundColor Cyan
Write-Host "========================================`n" -ForegroundColor Cyan

$projects = @(
    "01-Calculator",
    "02-TodoList", 
    "03-StringUtilities",
    "04-ArrayUtilities",
    "05-FileManager",
    "06-StudentManagement",
    "07-BankingSystem",
    "08-DataAnalyzer"
)

foreach ($project in $projects) {
    Write-Host "`n========================================" -ForegroundColor Yellow
    Write-Host "Running $project..." -ForegroundColor Yellow
    Write-Host "========================================`n" -ForegroundColor Yellow
    
    Set-Location $project
    dotnet run
    Set-Location ..
    
    Write-Host "`nPress any key to continue to next project..." -ForegroundColor Gray
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
    Clear-Host
}
