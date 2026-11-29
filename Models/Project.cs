
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementCFD.Models
{
    public class Project
    {
        public int ProjectId { get; set; }

        [Required(ErrorMessage = "Project name is required")]
        [StringLength(100)]
        public string ProjectName { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        // Navigation property
        public ICollection<EmployeeProject> EmployeeProjects { get; set; }
            = new List<EmployeeProject>();
    }
}
