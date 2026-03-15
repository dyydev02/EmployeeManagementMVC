namespace EmployeeManagement.Domain.Entities
{
    public class Employee
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; }
        public DateTime DayOfBirth { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
        public string Status { get; set; }

    }
}
