
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementCFD.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Department name is required")]
        [StringLength(100)]
        public string DepartmentName { get; set; } = string.Empty;

        // One department has many employees
        public ICollection<Employee> Employees { get; set; }
            = new List<Employee>();
    }
}
