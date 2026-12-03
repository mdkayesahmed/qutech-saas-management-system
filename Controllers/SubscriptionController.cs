using KayesAhmed_Lab2.Data;
using KayesAhmed_Lab2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KayesAhmed_Lab2.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class SubscriptionsController : Controller
    {
        private readonly QuTechDbContext _context;

        public SubscriptionsController(QuTechDbContext context)
        {
            _context = context;
        }

        // READ: Display subscriptions with customer and plan information.
        public async Task<IActionResult> Index()
        {
            var subscriptions = await _context.Subscriptions
                .Include(s => s.Customer)
                .Include(s => s.SubscriptionPlan)
                .AsNoTracking()
                .OrderByDescending(s => s.StartDate)
                .ToListAsync();

            return View(subscriptions);
        }

        // Populate dropdown lists.
        private async Task LoadDropdownsAsync(
            int? selectedCustomer = null,
            int? selectedPlan = null)
        {
            var customers = await _context.Customers
                .AsNoTracking()
                .OrderBy(c => c.BusinessName)
                .ToListAsync();

            var plans = await _context.SubscriptionPlans
                .AsNoTracking()
                .OrderBy(p => p.PlanName)
                .ToListAsync();

            ViewBag.Customers = new SelectList(
                customers, "CustomerId", "BusinessName", selectedCustomer);

            ViewBag.Plans = new SelectList(
                plans, "SubscriptionPlanId", "PlanName", selectedPlan);
        }

        // CREATE: Display form.
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdownsAsync();
            return View(new Subscription());
        }

        // CREATE: Save subscription.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("BusinessName,NumberOfUsers,Status,StartDate,CustomerId,SubscriptionPlanId")]
            Subscription subscription)
        {
            await ValidateRelationshipsAsync(subscription);

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(
                    subscription.CustomerId,
                    subscription.SubscriptionPlanId);

                return View(subscription);
            }

            _context.Subscriptions.Add(subscription);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Subscription created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // DETAILS: View a subscription.
        public async Task<IActionResult> Details(int id)
        {
            var subscription = await _context.Subscriptions
                .Include(s => s.Customer)
                .Include(s => s.SubscriptionPlan)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SubscriptionId == id);

            if (subscription == null)
                return NotFound();

            return View(subscription);
        }

        // EDIT: Display form.
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var subscription = await _context.Subscriptions.FindAsync(id);

            if (subscription == null)
                return NotFound();

            await LoadDropdownsAsync(
                subscription.CustomerId,
                subscription.SubscriptionPlanId);

            return View(subscription);
        }

        // EDIT: Save changes.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("SubscriptionId,BusinessName,NumberOfUsers,Status,StartDate,CustomerId,SubscriptionPlanId")]
            Subscription input)
        {
            if (id != input.SubscriptionId)
                return NotFound();

            await ValidateRelationshipsAsync(input);

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(
                    input.CustomerId,
                    input.SubscriptionPlanId);

                return View(input);
            }

            var subscription = await _context.Subscriptions.FindAsync(id);

            if (subscription == null)
                return NotFound();

            subscription.BusinessName = input.BusinessName;
            subscription.NumberOfUsers = input.NumberOfUsers;
            subscription.Status = input.Status;
            subscription.StartDate = input.StartDate;
            subscription.CustomerId = input.CustomerId;
            subscription.SubscriptionPlanId = input.SubscriptionPlanId;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Subscription updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // DELETE: Display confirmation.
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var subscription = await _context.Subscriptions
                .Include(s => s.Customer)
                .Include(s => s.SubscriptionPlan)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SubscriptionId == id);

            if (subscription == null)
                return NotFound();

            return View(subscription);
        }

        // DELETE: Remove subscription if no invoices exist.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subscription = await _context.Subscriptions.FindAsync(id);

            if (subscription == null)
                return NotFound();

            bool hasInvoices = await _context.Invoices
                .AnyAsync(i => i.SubscriptionId == id);

            if (hasInvoices)
            {
                TempData["Error"] =
                    "Cannot delete a subscription with existing invoices.";

                return RedirectToAction(nameof(Index));
            }

            // Remove module assignments before deleting subscription.
            var assignments = await _context.SubscriptionModules
                .Where(sm => sm.SubscriptionId == id)
                .ToListAsync();

            _context.SubscriptionModules.RemoveRange(assignments);
            _context.Subscriptions.Remove(subscription);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Subscription deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Verify that selected foreign keys exist in the database.
        private async Task ValidateRelationshipsAsync(Subscription subscription)
        {
            if (subscription.CustomerId > 0 &&
                !await _context.Customers.AnyAsync(
                    c => c.CustomerId == subscription.CustomerId))
            {
                ModelState.AddModelError(
                    nameof(Subscription.CustomerId),
                    "The selected customer does not exist.");
            }

            if (subscription.SubscriptionPlanId > 0 &&
                !await _context.SubscriptionPlans.AnyAsync(
                    p => p.SubscriptionPlanId == subscription.SubscriptionPlanId))
            {
                ModelState.AddModelError(
                    nameof(Subscription.SubscriptionPlanId),
                    "The selected subscription plan does not exist.");
            }
        }
    }
}