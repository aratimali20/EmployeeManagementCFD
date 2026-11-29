
using EmployeeManagementCFD.Data;
using EmployeeManagementCFD.Models;
using EmployeeManagementCFD.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementCFD.Controllers
{
    public class EmployeeProjectController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeProjectController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Load Employee and Project dropdowns
        private async Task LoadDropdowns()
        {
            ViewBag.Employees = new SelectList(
                await _context.Employees
                    .OrderBy(e => e.EmployeeName)
                    .ToListAsync(),
                "EmployeeId",
                "EmployeeName");

            ViewBag.Projects = new SelectList(
                await _context.Projects
                    .OrderBy(p => p.ProjectName)
                    .ToListAsync(),
                "ProjectId",
                "ProjectName");
        }

        // Assignment List
        public async Task<IActionResult> Index()
        {
            var assignments = await _context.EmployeeProjects
                .Include(ep => ep.Employee)
                .Include(ep => ep.Project)
                .OrderByDescending(ep => ep.AssignedDate)
                .ToListAsync();

            return View(assignments);
        }

        // Assign Project - GET
        public async Task<IActionResult> Create()
        {
            if (!await _context.Employees.AnyAsync() ||
                !await _context.Projects.AnyAsync())
            {
                TempData["Error"] =
                    "Please add at least one Employee and one Project first.";

                return RedirectToAction("Index", "Home");
            }

            var model = new EmployeeProjectViewModel
            {
                AssignedDate = DateTime.Today
            };

            await LoadDropdowns();

            return View(model);
        }

        // Assign Project - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeProjectViewModel model)
        {
            if (ModelState.IsValid)
            {
                bool employeeExists = await _context.Employees
                    .AnyAsync(e => e.EmployeeId == model.EmployeeId);

                bool projectExists = await _context.Projects
                    .AnyAsync(p => p.ProjectId == model.ProjectId);

                if (!employeeExists || !projectExists)
                {
                    ModelState.AddModelError("",
                        "Selected Employee or Project does not exist.");
                }
                else
                {
                    bool alreadyAssigned = await _context.EmployeeProjects
                        .AnyAsync(ep =>
                            ep.EmployeeId == model.EmployeeId &&
                            ep.ProjectId == model.ProjectId);

                    if (alreadyAssigned)
                    {
                        ModelState.AddModelError("ProjectId",
                            "This employee is already assigned to this project.");
                    }
                    else
                    {
                        var assignment = new EmployeeProject
                        {
                            EmployeeId = model.EmployeeId,
                            ProjectId = model.ProjectId,
                            AssignedDate = model.AssignedDate
                        };

                        _context.EmployeeProjects.Add(assignment);
                        await _context.SaveChangesAsync();

                        TempData["Success"] =
                            "Employee assigned to project successfully!";

                        return RedirectToAction(nameof(Index));
                    }
                }
            }

            await LoadDropdowns();
            return View(model);
        }

        // Remove Assignment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var assignment = await _context.EmployeeProjects.FindAsync(id);

            if (assignment == null)
                return NotFound();

            _context.EmployeeProjects.Remove(assignment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Project assignment removed successfully!";

            return RedirectToAction(nameof(Index));
        }
    }
}
