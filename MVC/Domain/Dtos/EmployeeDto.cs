namespace EmployeeManagement.Domain.Dtos
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; }
        public DateTime DayOfBirth { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = null!;
        public string Status { get; set; }
    }
}
