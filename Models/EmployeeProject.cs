
namespace EmployeeManagementCFD.Models
{
    public class EmployeeProject
    {
        public int EmployeeProjectId { get; set; }

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public DateTime AssignedDate { get; set; }
    }
}
