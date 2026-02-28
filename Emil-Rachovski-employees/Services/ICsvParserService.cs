using Emil_Rachovski_employees.Models;

namespace Emil_Rachovski_employees.Services
{
    public interface ICsvParserService
    {
        Task<List<EmployeeProject>> ParseCsvAsync(Stream fileStream);
    }
}