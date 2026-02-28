using System.Globalization;
using Emil_Rachovski_employees.Models;
using System.Globalization;

namespace Emil_Rachovski_employees.Services
{
    public class CsvParserService : ICsvParserService
    {
        private static readonly string[] DateFormats = new[]
        {
            "yyyy-MM-dd",
            "MM/dd/yyyy",
            "dd/MM/yyyy",
            "dd.MM.yyyy",
            "dd-MMM-yyyy",
            "yyyy/MM/dd",
            "M/d/yyyy",
            "d/M/yyyy",
            "d.M.yyyy",
            "yyyy.MM.dd"
        };

        public async Task<List<EmployeeProject>> ParseCsvAsync(Stream fileStream)
        {
            var employeeProjects = new List<EmployeeProject>();

            using var reader = new StreamReader(fileStream);
            string? line;
            int lineNumber = 0;
            bool isFirstLine = true;

            while ((line = await reader.ReadLineAsync()) != null)
            {
                lineNumber++;

                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // Skip header row if it exists (detect by checking if first column is "EmpID" or non-numeric)
                if (isFirstLine)
                {
                    isFirstLine = false;
                    var firstColumn = line.Split(',')[0].Trim();
                    if (!int.TryParse(firstColumn, out _))
                    {
                        continue;
                    }
                }

                var parts = line.Split(',');

                if (parts.Length != 4)
                    throw new FormatException($"Line {lineNumber}: Expected 4 columns, found {parts.Length}");

                try
                {
                    int empId = int.Parse(parts[0].Trim());
                    int projectId = int.Parse(parts[1].Trim());
                    DateTime dateFrom = ParseDate(parts[2].Trim(), lineNumber, "DateFrom");
                    DateTime? dateTo = ParseDateTo(parts[3].Trim(), lineNumber);

                    employeeProjects.Add(new EmployeeProject(empId, projectId, dateFrom, dateTo));
                }
                catch (Exception ex) when (ex is not FormatException)
                {
                    throw new FormatException($"Line {lineNumber}: Error parsing data - {ex.Message}", ex);
                }
            }

            return employeeProjects;
        }

        private DateTime ParseDate(string dateString, int lineNumber, string fieldName)
        {
            if (DateTime.TryParseExact(dateString, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                return result;

            if (DateTime.TryParse(dateString, out result))
                return result;
            
            throw new FormatException($"Line {lineNumber}: Unable to parse {fieldName} '{dateString}'");
        }

        private DateTime? ParseDateTo(string dateString, int lineNumber)
        {
            if (string.Equals(dateString, "NULL", StringComparison.OrdinalIgnoreCase))
                return null;

            return ParseDate(dateString, lineNumber, "DateTo");
        }
    }
}
