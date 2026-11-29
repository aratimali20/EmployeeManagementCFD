
namespace EmployeeManagementCFD.ViewModels
{
    public class DepartmentSummaryViewModel
    {
        public string DepartmentName { get; set; } = string.Empty;

        public int EmployeeCount { get; set; }

        public decimal AverageSalary { get; set; }
    }
}
