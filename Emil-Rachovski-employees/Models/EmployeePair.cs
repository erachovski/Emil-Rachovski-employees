namespace Emil_Rachovski_employees.Models
{
    public class EmployeePair
    {
        public int EmployeeId1 { get; set; }
        public int EmployeeId2 { get; set; }
        public int TotalDaysWorked { get; set; }

        public EmployeePair(int employeeId1, int employeeId2, int totalDaysWorked)
        {
            EmployeeId1 = employeeId1;
            EmployeeId2 = employeeId2;
            TotalDaysWorked = totalDaysWorked;
        }
    }
}