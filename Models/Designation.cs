
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementCFD.Models
{
    public class Designation
    {
        [Key]
        public int DesignationId { get; set; }

        [Required(ErrorMessage = "Designation name is required")]
        [StringLength(100)]
        public string DesignationName { get; set; } = string.Empty;

        public ICollection<Employee> Employees { get; set; }
            = new List<Employee>();
    }
}
