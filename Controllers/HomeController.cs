
using EmployeeManagementCFD.Data;
using EmployeeManagementCFD.Models;
using EmployeeManagementCFD.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace EmployeeManagementCFD.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // D09: Dashboard Statistics
        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;

            var dashboard = new DashboardViewModel
            {
                // Employee Statistics
                TotalEmployees = await _context.Employees.CountAsync(),

                ActiveEmployees = await _context.Employees
                    .CountAsync(e => e.IsActive),

                InactiveEmployees = await _context.Employees
                    .CountAsync(e => !e.IsActive),

                // Department and Designation Statistics
                TotalDepartments = await _context.Departments.CountAsync(),

                TotalDesignations = await _context.Designations.CountAsync(),

                // Average Salary
                AverageSalary = await _context.Employees
                    .Select(e => (decimal?)e.Salary)
                    .AverageAsync() ?? 0,

                // Employees Hired This Month
                HiresThisMonth = await _context.Employees
                    .CountAsync(e =>
                        e.JoiningDate.Month == today.Month &&
                        e.JoiningDate.Year == today.Year),

                // Department-wise Employee Count
                DepartmentSummary = await _context.Departments
                    .Select(d => new DepartmentEmployeeCountViewModel
                    {
                        DepartmentName = d.DepartmentName,
                        EmployeeCount = d.Employees.Count()
                    })
                    .OrderByDescending(d => d.EmployeeCount)
                    .ToListAsync()
            };

            return View(dashboard);
        }

        // Privacy Page
        public IActionResult Privacy()
        {
            return View();
        }

        // Error Page
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}
