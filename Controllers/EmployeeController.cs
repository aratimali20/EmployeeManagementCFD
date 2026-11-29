
using EmployeeManagementCFD.Data;
using EmployeeManagementCFD.Models;
using EmployeeManagementCFD.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace EmployeeManagementCFD.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Load Department and Designation Dropdowns
        private async Task LoadDropdowns(EmployeeViewModel model)
        {
            model.Departments = await _context.Departments
                .AsNoTracking()
                .OrderBy(d => d.DepartmentName)
                .Select(d => new SelectListItem
                {
                    Value = d.DepartmentId.ToString(),
                    Text = d.DepartmentName
                })
                .ToListAsync();

            model.Designations = await _context.Designations
                .AsNoTracking()
                .OrderBy(d => d.DesignationName)
                .Select(d => new SelectListItem
                {
                    Value = d.DesignationId.ToString(),
                    Text = d.DesignationName
                })
                .ToListAsync();
        }

        // D08: Search, Sorting and Pagination
        public async Task<IActionResult> Index(
            string? searchString,
            string? sortOrder,
            int? pageNumber)
        {
            int pageSize = 5;

            var query = _context.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                query = query.Where(e =>
                    e.EmployeeName.Contains(searchString) ||
                    e.Email.Contains(searchString));
            }

            ViewBag.NameSortParm =
                sortOrder == "Name" ? "name_desc" : "Name";

            ViewBag.SalarySortParm =
                sortOrder == "Salary" ? "salary_desc" : "Salary";

            ViewBag.DateSortParm =
                sortOrder == "JoiningDate" ? "date_desc" : "JoiningDate";

            switch (sortOrder)
            {
                case "Name":
                    query = query.OrderBy(e => e.EmployeeName);
                    break;

                case "name_desc":
                    query = query.OrderByDescending(e => e.EmployeeName);
                    break;

                case "Salary":
                    query = query.OrderBy(e => e.Salary);
                    break;

                case "salary_desc":
                    query = query.OrderByDescending(e => e.Salary);
                    break;

                case "JoiningDate":
                    query = query.OrderBy(e => e.JoiningDate);
                    break;

                case "date_desc":
                    query = query.OrderByDescending(e => e.JoiningDate);
                    break;

                default:
                    query = query.OrderBy(e => e.EmployeeName);
                    break;
            }

            int totalRecords = await query.CountAsync();

            int totalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize);

            int currentPage = Math.Max(pageNumber ?? 1, 1);

            currentPage = totalPages > 0
                ? Math.Min(currentPage, totalPages)
                : 1;

            var employees = await query
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentFilter = searchString;
            ViewBag.CurrentSort = sortOrder;
            ViewBag.PageNumber = currentPage;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalRecords = totalRecords;

            return View(employees);
        }

        // D01: Employees earning more than 50000
        public async Task<IActionResult> SalaryAbove50000()
        {
            var employees = await _context.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .Where(e => e.Salary > 50000)
                .OrderByDescending(e => e.Salary)
                .ToListAsync();

            return View("Index", employees);
        }

        // GET: Employee/Create
        public async Task<IActionResult> Create()
        {
            var model = new EmployeeViewModel
            {
                JoiningDate = DateTime.Today,
                IsActive = true,
                Role = "User"
            };

            await LoadDropdowns(model);
            return View(model);
        }

        // POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns(model);
                return View(model);
            }

            bool emailExists = await _context.Employees
                .AnyAsync(e => e.Email == model.Email);

            if (emailExists)
            {
                ModelState.AddModelError(
                    "Email", "This email already exists.");

                await LoadDropdowns(model);
                return View(model);
            }

            bool departmentExists = await _context.Departments
                .AnyAsync(d => d.DepartmentId == model.DepartmentId);

            if (!departmentExists)
            {
                ModelState.AddModelError(
                    "DepartmentId", "Please select a valid department.");

                await LoadDropdowns(model);
                return View(model);
            }

            if (model.DesignationId.HasValue)
            {
                bool designationExists = await _context.Designations
                    .AnyAsync(d => d.DesignationId == model.DesignationId.Value);

                if (!designationExists)
                {
                    ModelState.AddModelError(
                        "DesignationId", "Please select a valid designation.");

                    await LoadDropdowns(model);
                    return View(model);
                }
            }

            if (model.Role != "Admin" && model.Role != "User")
            {
                ModelState.AddModelError(
                    "Role", "Please select a valid role.");

                await LoadDropdowns(model);
                return View(model);
            }

            var employee = new Employee
            {
                EmployeeName = model.EmployeeName,
                Email = model.Email,
                Salary = model.Salary,
                JoiningDate = model.JoiningDate,
                DepartmentId = model.DepartmentId,
                DesignationId = model.DesignationId,
                IsActive = model.IsActive,
                Role = model.Role
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Employee created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Employee/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var employee = await _context.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null)
                return NotFound();

            return View(employee);
        }

        // GET: Employee/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var employee = await _context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null)
                return NotFound();

            var model = new EmployeeViewModel
            {
                EmployeeId = employee.EmployeeId,
                EmployeeName = employee.EmployeeName,
                Email = employee.Email,
                Salary = employee.Salary,
                JoiningDate = employee.JoiningDate,
                DepartmentId = employee.DepartmentId,
                DesignationId = employee.DesignationId,
                IsActive = employee.IsActive,
                Role = employee.Role
            };

            await LoadDropdowns(model);
            return View(model);
        }

        // POST: Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, EmployeeViewModel model)
        {
            if (id != model.EmployeeId)
                return NotFound();

            if (!ModelState.IsValid)
            {
                await LoadDropdowns(model);
                return View(model);
            }

            bool emailExists = await _context.Employees
                .AnyAsync(e => e.Email == model.Email && e.EmployeeId != id);

            if (emailExists)
            {
                ModelState.AddModelError(
                    "Email", "This email already exists.");

                await LoadDropdowns(model);
                return View(model);
            }

            bool departmentExists = await _context.Departments
                .AnyAsync(d => d.DepartmentId == model.DepartmentId);

            if (!departmentExists)
            {
                ModelState.AddModelError(
                    "DepartmentId", "Please select a valid department.");

                await LoadDropdowns(model);
                return View(model);
            }

            if (model.DesignationId.HasValue)
            {
                bool designationExists = await _context.Designations
                    .AnyAsync(d => d.DesignationId == model.DesignationId.Value);

                if (!designationExists)
                {
                    ModelState.AddModelError(
                        "DesignationId", "Please select a valid designation.");

                    await LoadDropdowns(model);
                    return View(model);
                }
            }

            if (model.Role != "Admin" && model.Role != "User")
            {
                ModelState.AddModelError(
                    "Role", "Please select a valid role.");

                await LoadDropdowns(model);
                return View(model);
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null)
                return NotFound();

            employee.EmployeeName = model.EmployeeName;
            employee.Email = model.Email;
            employee.Salary = model.Salary;
            employee.JoiningDate = model.JoiningDate;
            employee.DepartmentId = model.DepartmentId;
            employee.DesignationId = model.DesignationId;
            employee.IsActive = model.IsActive;
            employee.Role = model.Role;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Employee updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Employee/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var employee = await _context.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null)
                return NotFound();

            return View(employee);
        }

        // POST: Employee/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null)
                return NotFound();

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Employee deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        // D02: Search employees by name or email
        public async Task<IActionResult> Search(string? searchString)
        {
            var query = _context.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                query = query.Where(e =>
                    e.EmployeeName.Contains(searchString) ||
                    e.Email.Contains(searchString));
            }

            var employees = await query
                .OrderBy(e => e.EmployeeName)
                .ToListAsync();

            return View("Index", employees);
        }

        // D03: Employee report using LINQ projection
        public async Task<IActionResult> EmployeeReport()
        {
            var employees = await _context.Employees
                .AsNoTracking()
                .Select(e => new EmployeeReportViewModel
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    Email = e.Email,
                    Salary = e.Salary,
                    DepartmentName = e.Department != null
                        ? e.Department.DepartmentName
                        : "Not Assigned",
                    DesignationName = e.Designation != null
                        ? e.Designation.DesignationName
                        : "Not Assigned"
                })
                .OrderBy(e => e.EmployeeName)
                .ToListAsync();

            return View(employees);
        }

        // D04: Group employees by Department
        public async Task<IActionResult> DepartmentSummary()
        {
            var summary = await _context.Employees
                .AsNoTracking()
                .GroupBy(e => e.Department!.DepartmentName)
                .Select(g => new DepartmentSummaryViewModel
                {
                    DepartmentName = g.Key,
                    EmployeeCount = g.Count(),
                    AverageSalary = g.Average(e => e.Salary)
                })
                .OrderBy(x => x.DepartmentName)
                .ToListAsync();

            return View(summary);
        }

        // D05: Top 5 highest-paid employees, including ties
        public async Task<IActionResult> Top5HighestPaid()
        {
            var topSalaries = await _context.Employees
                .AsNoTracking()
                .OrderByDescending(e => e.Salary)
                .Select(e => e.Salary)
                .Take(5)
                .ToListAsync();

            var employees = new List<Employee>();

            if (topSalaries.Any())
            {
                decimal cutoffSalary = topSalaries.Last();

                employees = await _context.Employees
                    .AsNoTracking()
                    .Include(e => e.Department)
                    .Include(e => e.Designation)
                    .Where(e => e.Salary >= cutoffSalary)
                    .OrderByDescending(e => e.Salary)
                    .ThenBy(e => e.EmployeeName)
                    .ToListAsync();
            }

            return View(employees);
        }

        // D06: Department-wise Salary Summary
        public async Task<IActionResult> DepartmentSalarySummary()
        {
            var summary = await _context.Departments
                .AsNoTracking()
                .Select(d => new DepartmentSalaryViewModel
                {
                    DepartmentName = d.DepartmentName,
                    EmployeeCount = d.Employees.Count(),

                    MinimumSalary = d.Employees
                        .Select(e => (decimal?)e.Salary)
                        .Min() ?? 0,

                    MaximumSalary = d.Employees
                        .Select(e => (decimal?)e.Salary)
                        .Max() ?? 0,

                    AverageSalary = d.Employees
                        .Select(e => (decimal?)e.Salary)
                        .Average() ?? 0,

                    TotalSalary = d.Employees.Sum(e => e.Salary)
                })
                .OrderBy(d => d.DepartmentName)
                .ToListAsync();

            return View(summary);
        }

        // D07: INNER JOIN REPORT
        public async Task<IActionResult> InnerJoinReport()
        {
            var report = await (
                from e in _context.Employees
                join d in _context.Departments
                    on e.DepartmentId equals d.DepartmentId
                join des in _context.Designations
                    on e.DesignationId equals (int?)des.DesignationId
                select new EmployeeJoinViewModel
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    Email = e.Email,
                    DepartmentName = d.DepartmentName,
                    DesignationName = des.DesignationName,
                    Salary = e.Salary
                })
                .AsNoTracking()
                .ToListAsync();

            return View(report);
        }

        // D07: LEFT JOIN REPORT
        public async Task<IActionResult> LeftJoinReport()
        {
            var report = await (
                from e in _context.Employees

                join d in _context.Departments
                    on e.DepartmentId equals d.DepartmentId

                join des in _context.Designations
                    on e.DesignationId equals (int?)des.DesignationId
                    into designationGroup

                from des in designationGroup.DefaultIfEmpty()

                select new EmployeeJoinViewModel
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    Email = e.Email,
                    DepartmentName = d.DepartmentName,
                    DesignationName = des == null
                        ? "Not Assigned"
                        : des.DesignationName,
                    Salary = e.Salary
                })
                .AsNoTracking()
                .ToListAsync();

            return View(report);
        }

        // D10: Employee Search Report with Advanced Filters
        public async Task<IActionResult> EmployeeSearchReport(
            string? searchString,
            int? departmentId,
            int? designationId,
            decimal? minSalary,
            decimal? maxSalary,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var viewModel = new EmployeeSearchReportViewModel
            {
                SearchString = searchString,
                DepartmentId = departmentId,
                DesignationId = designationId,
                MinSalary = minSalary,
                MaxSalary = maxSalary,
                FromDate = fromDate,
                ToDate = toDate
            };

            viewModel.Departments = await _context.Departments
                .AsNoTracking()
                .OrderBy(d => d.DepartmentName)
                .Select(d => new SelectListItem
                {
                    Value = d.DepartmentId.ToString(),
                    Text = d.DepartmentName
                })
                .ToListAsync();

            viewModel.Designations = await _context.Designations
                .AsNoTracking()
                .OrderBy(d => d.DesignationName)
                .Select(d => new SelectListItem
                {
                    Value = d.DesignationId.ToString(),
                    Text = d.DesignationName
                })
                .ToListAsync();

            // Validate Filters
            if (minSalary < 0 || maxSalary < 0)
            {
                ModelState.AddModelError(
                    "", "Salary cannot be negative.");
            }

            if (minSalary.HasValue &&
                maxSalary.HasValue &&
                minSalary.Value > maxSalary.Value)
            {
                ModelState.AddModelError(
                    "", "Minimum salary cannot exceed maximum salary.");
            }

            if (fromDate.HasValue &&
                toDate.HasValue &&
                fromDate.Value.Date > toDate.Value.Date)
            {
                ModelState.AddModelError(
                    "", "From Date cannot be later than To Date.");
            }

            if (!ModelState.IsValid)
                return View(viewModel);

            var query = _context.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                query = query.Where(e =>
                    e.EmployeeName.Contains(searchString) ||
                    e.Email.Contains(searchString));
            }

            if (departmentId.HasValue)
            {
                query = query.Where(e =>
                    e.DepartmentId == departmentId.Value);
            }

            if (designationId.HasValue)
            {
                query = query.Where(e =>
                    e.DesignationId == designationId.Value);
            }

            if (minSalary.HasValue)
            {
                query = query.Where(e =>
                    e.Salary >= minSalary.Value);
            }

            if (maxSalary.HasValue)
            {
                query = query.Where(e =>
                    e.Salary <= maxSalary.Value);
            }

            if (fromDate.HasValue)
            {
                var startDate = fromDate.Value.Date;

                query = query.Where(e =>
                    e.JoiningDate >= startDate);
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);

                query = query.Where(e =>
                    e.JoiningDate < endDate);
            }

            viewModel.Employees = await query
                .OrderBy(e => e.EmployeeName)
                .Select(e => new EmployeeReportViewModel
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    Email = e.Email,
                    Salary = e.Salary,

                    DepartmentName = e.Department != null
                        ? e.Department.DepartmentName
                        : "Not Assigned",

                    DesignationName = e.Designation != null
                        ? e.Designation.DesignationName
                        : "Not Assigned"
                })
                .ToListAsync();

            return View(viewModel);
        }

        // D10: Export Filtered Employee Report to CSV
        public async Task<IActionResult> ExportEmployeeReportCsv(
            string? searchString,
            int? departmentId,
            int? designationId,
            decimal? minSalary,
            decimal? maxSalary,
            DateTime? fromDate,
            DateTime? toDate)
        {
            if (minSalary < 0 || maxSalary < 0 ||
                (minSalary.HasValue && maxSalary.HasValue &&
                 minSalary.Value > maxSalary.Value) ||
                (fromDate.HasValue && toDate.HasValue &&
                 fromDate.Value.Date > toDate.Value.Date))
            {
                return BadRequest("Invalid search filters.");
            }

            var query = _context.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                query = query.Where(e =>
                    e.EmployeeName.Contains(searchString) ||
                    e.Email.Contains(searchString));
            }

            if (departmentId.HasValue)
            {
                query = query.Where(e =>
                    e.DepartmentId == departmentId.Value);
            }

            if (designationId.HasValue)
            {
                query = query.Where(e =>
                    e.DesignationId == designationId.Value);
            }

            if (minSalary.HasValue)
            {
                query = query.Where(e =>
                    e.Salary >= minSalary.Value);
            }

            if (maxSalary.HasValue)
            {
                query = query.Where(e =>
                    e.Salary <= maxSalary.Value);
            }

            if (fromDate.HasValue)
            {
                var startDate = fromDate.Value.Date;

                query = query.Where(e =>
                    e.JoiningDate >= startDate);
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);

                query = query.Where(e =>
                    e.JoiningDate < endDate);
            }

            var employees = await query
                .OrderBy(e => e.EmployeeName)
                .Select(e => new EmployeeReportViewModel
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    Email = e.Email,
                    Salary = e.Salary,

                    DepartmentName = e.Department != null
                        ? e.Department.DepartmentName
                        : "Not Assigned",

                    DesignationName = e.Designation != null
                        ? e.Designation.DesignationName
                        : "Not Assigned"
                })
                .ToListAsync();

            static string EscapeCsv(string? value)
            {
                value ??= "";

                if (value.Length > 0 &&
                    "=+-@\t\r".Contains(value[0]))
                {
                    value = "'" + value;
                }

                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            var csv = new StringBuilder();

            csv.AppendLine(
                "Employee ID,Employee Name,Email,Salary,Department,Designation");

            foreach (var employee in employees)
            {
                csv.AppendLine(string.Join(",",
                    EscapeCsv(employee.EmployeeId.ToString()),
                    EscapeCsv(employee.EmployeeName),
                    EscapeCsv(employee.Email),
                    EscapeCsv(employee.Salary.ToString("0.00")),
                    EscapeCsv(employee.DepartmentName),
                    EscapeCsv(employee.DesignationName)
                ));
            }

            var bytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(csv.ToString()))
                .ToArray();

            return File(
                bytes,
                "text/csv",
                "EmployeeReport.csv");
        }
    }
}
