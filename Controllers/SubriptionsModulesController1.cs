using KayesAhmed_Lab2.Data;
using KayesAhmed_Lab2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KayesAhmed_Lab2.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class SubscriptionModulesController : Controller
    {
        private readonly QuTechDbContext _context;

        public SubscriptionModulesController(QuTechDbContext context)
        {
            _context = context;
        }

        // Display all module assignments.
        public async Task<IActionResult> Index()
        {
            var assignments = await _context.SubscriptionModules
                .Include(sm => sm.Subscription)
                .Include(sm => sm.Module)
                .AsNoTracking()
                .OrderBy(sm => sm.SubscriptionId)
                .ToListAsync();

            return View(assignments);
        }

        // Load subscription and module dropdowns.
        private async Task LoadDropdownsAsync()
        {
            var subscriptions = await _context.Subscriptions
                .AsNoTracking()
                .OrderBy(s => s.BusinessName)
                .ToListAsync();

            var modules = await _context.Modules
                .AsNoTracking()
                .OrderBy(m => m.ModuleName)
                .ToListAsync();

            ViewBag.Subscriptions = new SelectList(
                subscriptions,
                "SubscriptionId",
                "BusinessName");

            ViewBag.Modules = new SelectList(
                modules,
                "ModuleId",
                "ModuleName");
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdownsAsync();

            return View(new SubscriptionModule());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("SubscriptionId,ModuleId")] SubscriptionModule input)
        {
            if (!await _context.Subscriptions
                .AnyAsync(s => s.SubscriptionId == input.SubscriptionId))
            {
                ModelState.AddModelError(
                    nameof(input.SubscriptionId),
                    "Select an existing subscription.");
            }

            if (!await _context.Modules
                .AnyAsync(m => m.ModuleId == input.ModuleId))
            {
                ModelState.AddModelError(
                    nameof(input.ModuleId),
                    "Select an existing module.");
            }

            bool exists = await _context.SubscriptionModules
                .AnyAsync(sm =>
                    sm.SubscriptionId == input.SubscriptionId &&
                    sm.ModuleId == input.ModuleId);

            if (exists)
            {
                ModelState.AddModelError(
                    "",
                    "This module is already assigned to the subscription.");
            }

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync();
                return View(input);
            }

            input.AddedDate = DateTime.UtcNow;

            _context.SubscriptionModules.Add(input);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Module assigned successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Remove an assignment.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            var assignment = await _context.SubscriptionModules
                .FindAsync(id);

            if (assignment == null)
                return NotFound();

            _context.SubscriptionModules.Remove(assignment);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Module assignment removed.";

            return RedirectToAction(nameof(Index));
        }
    }
}