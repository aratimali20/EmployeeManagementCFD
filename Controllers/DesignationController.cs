
using EmployeeManagementCFD.Data;
using EmployeeManagementCFD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementCFD.Controllers
{
    public class DesignationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DesignationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Designation/Index
        public async Task<IActionResult> Index()
        {
            var designations = await _context.Designations
                .AsNoTracking()
                .OrderBy(d => d.DesignationName)
                .ToListAsync();

            return View(designations);
        }

        // GET: Designation/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var designation = await _context.Designations
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.DesignationId == id);

            if (designation == null)
                return NotFound();

            return View(designation);
        }

        // GET: Designation/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Designation/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Designation designation)
        {
            if (!ModelState.IsValid)
                return View(designation);

            bool exists = await _context.Designations
                .AnyAsync(d => d.DesignationName == designation.DesignationName);

            if (exists)
            {
                ModelState.AddModelError(
                    "DesignationName",
                    "This designation already exists.");

                return View(designation);
            }

            _context.Designations.Add(designation);
            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Designation created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Designation/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var designation = await _context.Designations
                .FindAsync(id);

            if (designation == null)
                return NotFound();

            return View(designation);
        }

        // POST: Designation/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, Designation designation)
        {
            if (id != designation.DesignationId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(designation);

            bool exists = await _context.Designations
                .AnyAsync(d =>
                    d.DesignationName == designation.DesignationName &&
                    d.DesignationId != id);

            if (exists)
            {
                ModelState.AddModelError(
                    "DesignationName",
                    "This designation already exists.");

                return View(designation);
            }

            try
            {
                _context.Designations.Update(designation);
                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Designation updated successfully.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Designations.AnyAsync(
                    d => d.DesignationId == id))
                    return NotFound();

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Designation/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var designation = await _context.Designations
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.DesignationId == id);

            if (designation == null)
                return NotFound();

            return View(designation);
        }

        // POST: Designation/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var designation = await _context.Designations
                .FindAsync(id);

            if (designation == null)
                return NotFound();

            _context.Designations.Remove(designation);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Designation deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
