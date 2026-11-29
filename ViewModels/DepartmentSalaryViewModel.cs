
namespace EmployeeManagementCFD.ViewModels
{
    public class DepartmentSalaryViewModel
    {
        public string DepartmentName { get; set; } = string.Empty;

        public decimal MinimumSalary { get; set; }

        public decimal MaximumSalary { get; set; }

        public decimal AverageSalary { get; set; }

        public decimal TotalSalary { get; set; }

        public int EmployeeCount { get; set; }
    }
}
