using KayesAhmed_Lab2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KayesAhmed_Lab2.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class AuditLogsController : Controller
    {
        public IActionResult Index()
        {
            // Dummy administrative activity
            var logs = new List<AuditLog>
            {
                new AuditLog
                {
                    AuditLogId = 1,
                    AdministratorName = "Kayes Ahmed",
                    Action = "Customer Created",
                    Details = "Registered ABC Technologies.",
                    ActionDate = new DateTime(2026, 4, 1, 9, 30, 0)
                },

                new AuditLog
                {
                    AuditLogId = 2,
                    AdministratorName = "Kayes Ahmed",
                    Action = "Subscription Updated",
                    Details = "Changed XYZ Company to Standard plan.",
                    ActionDate = new DateTime(2026, 4, 2, 11, 15, 0)
                },

                new AuditLog
                {
                    AuditLogId = 3,
                    AdministratorName = "Kayes Ahmed",
                    Action = "Invoice Generated",
                    Details = "Generated invoice INV-1003.",
                    ActionDate = new DateTime(2026, 4, 3, 14, 45, 0)
                }
            };

            return View(logs);
        }
    }
}