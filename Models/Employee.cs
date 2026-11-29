
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementCFD.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Employee name is required")]
        [StringLength(100)]
        public string EmployeeName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Range(1, 10000000)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }

        [Required(ErrorMessage = "Joining date is required")]
        [DataType(DataType.Date)]
        public DateTime JoiningDate { get; set; }

        // Department relationship
        [Required(ErrorMessage = "Select department")]
        public int DepartmentId { get; set; }

        public Department? Department { get; set; }

        // Designation relationship (optional)
        public int? DesignationId { get; set; }

        public Designation? Designation { get; set; }

        // Employee active status
        public bool IsActive { get; set; } = true;


        public string Role { get; set; } = "User";

        public ICollection<EmployeeProject> EmployeeProjects { get; set; }
    = new List<EmployeeProject>();
    }
}
