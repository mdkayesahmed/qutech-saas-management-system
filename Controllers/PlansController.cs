using KayesAhmed_Lab2.Data;
using KayesAhmed_Lab2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KayesAhmed_Lab2.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class PlansController : Controller
    {
        private readonly QuTechDbContext _context;

        public PlansController(QuTechDbContext context)
        {
            _context = context;
        }

        // READ: Display all subscription plans.
        public async Task<IActionResult> Index()
        {
            var plans = await _context.SubscriptionPlans
                .AsNoTracking()
                .OrderBy(p => p.PricePerUser)
                .ToListAsync();

            return View(plans);
        }

        // CREATE: Display the form.
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // CREATE: Save the new plan.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("PlanName,PricePerUser,Description")]
            SubscriptionPlan plan)
        {
            if (!ModelState.IsValid)
            {
                return View(plan);
            }

            _context.SubscriptionPlans.Add(plan);
            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Subscription plan created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // DETAILS: Display a specific plan.
        public async Task<IActionResult> Details(int id)
        {
            var plan = await _context.SubscriptionPlans
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    p => p.SubscriptionPlanId == id);

            if (plan == null)
            {
                return NotFound();
            }

            return View(plan);
        }

        // EDIT: Display the existing plan.
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var plan = await _context.SubscriptionPlans
                .FindAsync(id);

            if (plan == null)
            {
                return NotFound();
            }

            return View(plan);
        }

        // EDIT: Save updated plan information.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("SubscriptionPlanId,PlanName,PricePerUser,Description")]
            SubscriptionPlan input)
        {
            if (id != input.SubscriptionPlanId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(input);
            }

            var plan = await _context.SubscriptionPlans
                .FindAsync(id);

            if (plan == null)
            {
                return NotFound();
            }

            plan.PlanName = input.PlanName;
            plan.PricePerUser = input.PricePerUser;
            plan.Description = input.Description;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Subscription plan updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // DELETE: Display confirmation page.
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var plan = await _context.SubscriptionPlans
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    p => p.SubscriptionPlanId == id);

            if (plan == null)
            {
                return NotFound();
            }

            return View(plan);
        }

        // DELETE: Remove the plan after confirmation.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var plan = await _context.SubscriptionPlans
                .FindAsync(id);

            if (plan == null)
            {
                return NotFound();
            }

            // Prevent deleting a plan used by subscriptions.
            bool isUsed = await _context.Subscriptions
                .AnyAsync(s => s.SubscriptionPlanId == id);

            if (isUsed)
            {
                TempData["Error"] =
                    "Cannot delete this plan because it is used by existing subscriptions.";

                return RedirectToAction(nameof(Index));
            }

            _context.SubscriptionPlans.Remove(plan);
            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Subscription plan deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}