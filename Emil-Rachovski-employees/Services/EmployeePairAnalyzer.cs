using Emil_Rachovski_employees.Models;

namespace Emil_Rachovski_employees.Services
{
    public class EmployeePairAnalyzer : IEmployeePairAnalyzer
    {
        public EmployeePair? FindLongestCollaboratingPair(List<EmployeeProject> employeeProjects)
        {
            var pairCollaborations = new Dictionary<(int, int), int>();

            var projectGroups = employeeProjects.GroupBy(ep => ep.ProjectID);

            foreach (var projectGroup in projectGroups)
            {
                var employeesOnProject = projectGroup.ToList();

                for (int i = 0; i < employeesOnProject.Count; i++)
                {
                    for (int j = i + 1; j < employeesOnProject.Count; j++)
                    {
                        var emp1 = employeesOnProject[i];
                        var emp2 = employeesOnProject[j];

                        // Skip if same employee (self-pairing)
                        if (emp1.EmpID == emp2.EmpID)
                            continue;

                        int overlapDays = CalculateOverlapDays(emp1.DateFrom, emp1.DateTo, emp2.DateFrom, emp2.DateTo);

                        if (overlapDays > 0)
                        {
                            var pairKey = GetOrderedPair(emp1.EmpID, emp2.EmpID);

                            if (pairCollaborations.ContainsKey(pairKey))
                                pairCollaborations[pairKey] += overlapDays;
                            else
                                pairCollaborations[pairKey] = overlapDays;
                        }
                    }
                }
            }

            if (pairCollaborations.Count == 0)
                return null;

            var longestPair = pairCollaborations.OrderByDescending(kvp => kvp.Value).First();

            return new EmployeePair(longestPair.Key.Item1, longestPair.Key.Item2, longestPair.Value);
        }

        private int CalculateOverlapDays(DateTime start1, DateTime end1, DateTime start2, DateTime end2)
        {
            DateTime overlapStart = start1 > start2 ? start1 : start2;
            DateTime overlapEnd = end1 < end2 ? end1 : end2;

            if (overlapStart <= overlapEnd)
            {
                return (overlapEnd - overlapStart).Days + 1;
            }

            return 0;
        }

        private (int, int) GetOrderedPair(int empId1, int empId2)
        {
            return empId1 < empId2 ? (empId1, empId2) : (empId2, empId1);
        }

        public List<ProjectCollaboration> GetProjectCollaborations(List<EmployeeProject> employeeProjects, int employeeId1, int employeeId2)
        {
            var collaborations = new List<ProjectCollaboration>();

            var orderedPair = GetOrderedPair(employeeId1, employeeId2);

            var projectGroups = employeeProjects
                .Where(ep => ep.EmpID == orderedPair.Item1 || ep.EmpID == orderedPair.Item2)
                .GroupBy(ep => ep.ProjectID);

            foreach (var projectGroup in projectGroups)
            {
                var emp1Records = projectGroup.Where(ep => ep.EmpID == orderedPair.Item1).ToList();
                var emp2Records = projectGroup.Where(ep => ep.EmpID == orderedPair.Item2).ToList();

                if (emp1Records.Count == 0 || emp2Records.Count == 0)
                    continue;

                int totalOverlap = 0;

                foreach (var emp1Record in emp1Records)
                {
                    foreach (var emp2Record in emp2Records)
                    {
                        int overlap = CalculateOverlapDays(emp1Record.DateFrom, emp1Record.DateTo, emp2Record.DateFrom, emp2Record.DateTo);
                        totalOverlap += overlap;
                    }
                }

                if (totalOverlap > 0)
                {
                    collaborations.Add(new ProjectCollaboration(orderedPair.Item1, orderedPair.Item2, projectGroup.Key, totalOverlap));
                }
            }

            return collaborations.OrderByDescending(c => c.DaysWorked).ToList();
        }
    }
}
