namespace Emil_Rachovski_employees.Models
{
    public class EmployeeProject
    {
        public int EmpID { get; set; }
        public int ProjectID { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }

        public EmployeeProject(int empId, int projectId, DateTime dateFrom, DateTime? dateTo)
        {
            EmpID = empId;
            ProjectID = projectId;
            DateFrom = dateFrom;
            DateTo = dateTo ?? DateTime.Today;
        }
    }
}