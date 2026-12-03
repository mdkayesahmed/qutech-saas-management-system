using KayesAhmed_Lab2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KayesAhmed_Lab2.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class BillingController : Controller
    {
        public IActionResult Index()
        {
            // Dummy invoice records
            var invoices = new List<Invoice>
            {
                new Invoice
                {
                    InvoiceId = 1,
                    InvoiceNumber = "INV-1001",
                    Amount = 450,
                    IssueDate = new DateTime(2026, 4, 1),
                    DueDate = new DateTime(2026, 4, 15),
                    PaymentStatus = "Paid",
                    SubscriptionId = 101
                },

                new Invoice
                {
                    InvoiceId = 2,
                    InvoiceNumber = "INV-1002",
                    Amount = 160,
                    IssueDate = new DateTime(2026, 4, 1),
                    DueDate = new DateTime(2026, 4, 15),
                    PaymentStatus = "Pending",
                    SubscriptionId = 102
                },

                new Invoice
                {
                    InvoiceId = 3,
                    InvoiceNumber = "INV-1003",
                    Amount = 1200,
                    IssueDate = new DateTime(2026, 4, 1),
                    DueDate = new DateTime(2026, 4, 15),
                    PaymentStatus = "Overdue",
                    SubscriptionId = 103
                }
            };

            return View(invoices);
        }
    }
}