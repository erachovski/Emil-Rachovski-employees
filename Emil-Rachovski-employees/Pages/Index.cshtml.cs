using Emil_Rachovski_employees.Models;
using Emil_Rachovski_employees.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Emil_Rachovski_employees.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ICsvParserService _csvParserService;
        private readonly IEmployeePairAnalyzer _employeePairAnalyzer;

        public IndexModel(ICsvParserService csvParserService, IEmployeePairAnalyzer employeePairAnalyzer)
        {
            _csvParserService = csvParserService;
            _employeePairAnalyzer = employeePairAnalyzer;
        }

        [BindProperty]
        public IFormFile? UploadedFile { get; set; }

        public EmployeePair? LongestPair { get; set; }
        public List<ProjectCollaboration> ProjectCollaborations { get; set; } = new();
        public string? ErrorMessage { get; set; }
        public bool ShowResults { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (UploadedFile == null || UploadedFile.Length == 0)
            {
                ErrorMessage = "Please select a CSV file to upload.";
                return Page();
            }

            if (!UploadedFile.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                ErrorMessage = "Please upload a valid CSV file.";
                return Page();
            }

            try
            {
                List<EmployeeProject> employeeProjects;

                using (var stream = UploadedFile.OpenReadStream())
                {
                    employeeProjects = await _csvParserService.ParseCsvAsync(stream);
                }

                if (employeeProjects.Count == 0)
                {
                    ErrorMessage = "The CSV file is empty or contains no valid data.";
                    return Page();
                }

                LongestPair = _employeePairAnalyzer.FindLongestCollaboratingPair(employeeProjects);

                if (LongestPair == null)
                {
                    ErrorMessage = "No employee pairs found who worked together on common projects.";
                    return Page();
                }

                ProjectCollaborations = _employeePairAnalyzer.GetProjectCollaborations(
                    employeeProjects,
                    LongestPair.EmployeeId1,
                    LongestPair.EmployeeId2);

                ShowResults = true;
            }
            catch (FormatException ex)
            {
                ErrorMessage = $"Error parsing CSV file: {ex.Message}";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An unexpected error occurred: {ex.Message}";
            }

            return Page();
        }
    }
}