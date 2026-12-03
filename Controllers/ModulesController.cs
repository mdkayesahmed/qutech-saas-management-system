using KayesAhmed_Lab2.Data;
using KayesAhmed_Lab2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KayesAhmed_Lab2.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class ModulesController : Controller
    {
        private readonly QuTechDbContext _context;

        public ModulesController(QuTechDbContext context)
        {
            _context = context;
        }

        // Display all modules.
        public async Task<IActionResult> Index()
        {
            var modules = await _context.Modules
                .AsNoTracking()
                .OrderBy(m => m.ModuleName)
                .ToListAsync();

            return View(modules);
        }

        // Display create form.
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Module());
        }

        // Save new module.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ModuleName,Description,MonthlyPrice")] Module module)
        {
            if (!ModelState.IsValid)
                return View(module);

            _context.Modules.Add(module);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Module created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Display module details.
        public async Task<IActionResult> Details(int id)
        {
            var module = await _context.Modules
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ModuleId == id);

            if (module == null)
                return NotFound();

            return View(module);
        }

        // Display edit form.
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var module = await _context.Modules.FindAsync(id);

            if (module == null)
                return NotFound();

            return View(module);
        }

        // Save changes.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("ModuleId,ModuleName,Description,MonthlyPrice")]
            Module input)
        {
            if (id != input.ModuleId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(input);

            var module = await _context.Modules.FindAsync(id);

            if (module == null)
                return NotFound();

            module.ModuleName = input.ModuleName;
            module.Description = input.Description;
            module.MonthlyPrice = input.MonthlyPrice;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Module updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Display delete confirmation.
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var module = await _context.Modules
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ModuleId == id);

            if (module == null)
                return NotFound();

            return View(module);
        }

        // Delete module if it is not assigned to subscriptions.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var module = await _context.Modules.FindAsync(id);

            if (module == null)
                return NotFound();

            bool isAssigned = await _context.SubscriptionModules
                .AnyAsync(sm => sm.ModuleId == id);

            if (isAssigned)
            {
                TempData["Error"] =
                    "Cannot delete a module assigned to a subscription.";

                return RedirectToAction(nameof(Index));
            }

            _context.Modules.Remove(module);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Module deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}