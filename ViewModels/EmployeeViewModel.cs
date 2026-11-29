
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagementCFD.ViewModels
{
    public class EmployeeViewModel
    {
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Employee name is required")]
        [StringLength(100)]
        public string EmployeeName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Range(1, 10000000)]
        public decimal Salary { get; set; }

        [Required(ErrorMessage = "Joining date is required")]
        [DataType(DataType.Date)]
        public DateTime JoiningDate { get; set; }

        [Required(ErrorMessage = "Please select a department")]
        public int DepartmentId { get; set; }

        public int? DesignationId { get; set; }

        public bool IsActive { get; set; } = true;
        [Required(ErrorMessage = "Please select a role")]
        public string Role { get; set; } = string.Empty;

        public List<SelectListItem> Departments { get; set; }
            = new List<SelectListItem>();

        public List<SelectListItem> Designations { get; set; }
            = new List<SelectListItem>();


    }
}
