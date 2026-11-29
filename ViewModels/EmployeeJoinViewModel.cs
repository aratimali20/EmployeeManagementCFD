namespace EmployeeManagementCFD.ViewModels
{
    public class EmployeeJoinViewModel
    {
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string DepartmentName { get; set; } = string.Empty;

        public string? DesignationName { get; set; }

        public decimal Salary { get; set; }
    }
}