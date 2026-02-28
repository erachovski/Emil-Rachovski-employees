using Emil_Rachovski_employees.Models;

namespace Emil_Rachovski_employees.Services
{
    public interface IEmployeePairAnalyzer
    {
        EmployeePair? FindLongestCollaboratingPair(List<EmployeeProject> employeeProjects);
        List<ProjectCollaboration> GetProjectCollaborations(List<EmployeeProject> employeeProjects, int employeeId1, int employeeId2);
    }
}
