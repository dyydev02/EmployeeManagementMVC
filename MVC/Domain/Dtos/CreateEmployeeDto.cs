namespace EmployeeManagement.Domain.Dtos
{
    public class CreateEmployeeDto
    {
        public string EmployeeName { get; set; }
        public DateTime DayOfBirth { get; set; }
        public int DepartmentId { get; set; }

        public string Status { get; set; }
    }
}
