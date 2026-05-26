@echo off
echo ========================================
echo Building All C# Projects
echo ========================================

echo.
echo Building 01-Calculator...
dotnet build "01-Calculator\01-Calculator.csproj" --configuration Release

echo.
echo Building 02-TodoList...
dotnet build "02-TodoList\02-TodoList.csproj" --configuration Release

echo.
echo Building 03-StringUtilities...
dotnet build "03-StringUtilities\03-StringUtilities.csproj" --configuration Release

echo.
echo Building 04-ArrayUtilities...
dotnet build "04-ArrayUtilities\04-ArrayUtilities.csproj" --configuration Release

echo.
echo Building 05-FileManager...
dotnet build "05-FileManager\05-FileManager.csproj" --configuration Release

echo.
echo Building 06-StudentManagement...
dotnet build "06-StudentManagement\06-StudentManagement.csproj" --configuration Release

echo.
echo Building 07-BankingSystem...
dotnet build "07-BankingSystem\07-BankingSystem.csproj" --configuration Release

echo.
echo Building 08-DataAnalyzer...
dotnet build "08-DataAnalyzer\08-DataAnalyzer.csproj" --configuration Release

echo.
echo ========================================
echo Build Complete!
echo ========================================
pause
