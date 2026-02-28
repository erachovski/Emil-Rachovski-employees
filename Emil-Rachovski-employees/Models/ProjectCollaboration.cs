namespace Emil_Rachovski_employees.Models
{
    public class ProjectCollaboration
    {
        public int EmployeeId1 { get; set; }
        public int EmployeeId2 { get; set; }
        public int ProjectID { get; set; }
        public int DaysWorked { get; set; }

        public ProjectCollaboration(int employeeId1, int employeeId2, int projectId, int daysWorked)
        {
            EmployeeId1 = employeeId1;
            EmployeeId2 = employeeId2;
            ProjectID = projectId;
            DaysWorked = daysWorked;
        }
    }
}