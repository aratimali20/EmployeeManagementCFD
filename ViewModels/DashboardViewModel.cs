
namespace EmployeeManagementCFD.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalEmployees { get; set; }

        public int ActiveEmployees { get; set; }

        public int InactiveEmployees { get; set; }

        public int TotalDepartments { get; set; }

        public int TotalDesignations { get; set; }

        public decimal AverageSalary { get; set; }

        public int HiresThisMonth { get; set; }

        public List<DepartmentEmployeeCountViewModel> DepartmentSummary
        {
            get; set;
        } = new List<DepartmentEmployeeCountViewModel>();
    }

    public class DepartmentEmployeeCountViewModel
    {
        public string DepartmentName { get; set; } = string.Empty;

        public int EmployeeCount { get; set; }
    }
}
