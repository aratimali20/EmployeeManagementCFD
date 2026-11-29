
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagementCFD.ViewModels
{
    public class EmployeeSearchReportViewModel
    {
        // Employee Search
        public string? SearchString { get; set; }

        // Department Filter
        public int? DepartmentId { get; set; }

        // Designation Filter
        public int? DesignationId { get; set; }

        // Salary Range
        public decimal? MinSalary { get; set; }

        public decimal? MaxSalary { get; set; }

        // Joining Date Range
        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        // Employee Records
        public List<EmployeeReportViewModel> Employees { get; set; } = new();

        // Department Dropdown
        public List<SelectListItem> Departments { get; set; } = new();

        // Designation Dropdown
        public List<SelectListItem> Designations { get; set; } = new();
    }
}
