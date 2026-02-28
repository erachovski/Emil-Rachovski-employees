# Emil-Rachovski-employees

An ASP.NET Core Razor Pages application that identifies the pair of employees who have worked together on common projects for the longest period of time.

## Technology Stack
- .NET 8
- ASP.NET Core Razor Pages
- LINQ

## How to Run
1. Clone the repository
2. Navigate to `Emil-Rachovski-employees` folder
3. Run `dotnet run`
4. Open browser and upload a CSV file

## CSV Format
```
EmpID, ProjectID, DateFrom, DateTo
143, 12, 2013-11-01, 2014-01-05
218, 10, 2012-05-16, NULL
```

**Note:** DateTo can be NULL (represents today)

## Features
- Supports multiple date formats
- Displays employee pair with longest collaboration
- Shows detailed breakdown by project
