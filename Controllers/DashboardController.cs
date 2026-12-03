using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KayesAhmed_Lab2.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            // Dummy statistics for QuTech
            ViewBag.TotalCustomers = 125;
            ViewBag.ActiveSubscriptions = 98;
            ViewBag.MonthlyRevenue = 12450;
            ViewBag.PendingInvoices = 8;

            return View();
        }
    }
}