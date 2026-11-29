
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementCFD.ViewModels
{
    public class EmployeeProjectViewModel
    {
        [Required(ErrorMessage = "Please select an employee.")]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Please select a project.")]
        public int ProjectId { get; set; }

        [DataType(DataType.Date)]
        public DateTime AssignedDate { get; set; } = DateTime.Today;

        public List<SelectListItem> Employees { get; set; } = new();

        public List<SelectListItem> Projects { get; set; } = new();
    }
}
