using Microsoft.AspNetCore.Mvc;
using KayesAhmed_Lab2.Models;

namespace KayesAhmed_Lab2.Controllers
{
    public class SubscriptionsController : Controller
    {
        public IActionResult Index()
        {
            // Dummy subscription records
            var subscriptions = new List<Subscription>
            {
                new Subscription
                {
                    SubscriptionId = 101,
                    BusinessName = "ABC Technologies",
                    NumberOfUsers = 15,
                    Status = "Active",
                    StartDate = new DateTime(2026, 1, 15),
                    CustomerId = 1,
                    SubscriptionPlanId = 3,
                    SubscriptionPlan = new SubscriptionPlan
                    {
                        SubscriptionPlanId = 3,
                        PlanName = "Premium",
                        PricePerUser = 30
                    }
                },

                new Subscription
                {
                    SubscriptionId = 102,
                    BusinessName = "XYZ Company",
                    NumberOfUsers = 8,
                    Status = "Active",
                    StartDate = new DateTime(2026, 2, 10),
                    CustomerId = 2,
                    SubscriptionPlanId = 2,
                    SubscriptionPlan = new SubscriptionPlan
                    {
                        SubscriptionPlanId = 2,
                        PlanName = "Standard",
                        PricePerUser = 20
                    }
                },

                new Subscription
                {
                    SubscriptionId = 103,
                    BusinessName = "Tech Solutions",
                    NumberOfUsers = 30,
                    Status = "Pending",
                    StartDate = new DateTime(2026, 3, 5),
                    CustomerId = 3,
                    SubscriptionPlanId = 4,
                    SubscriptionPlan = new SubscriptionPlan
                    {
                        SubscriptionPlanId = 4,
                        PlanName = "Enterprise",
                        PricePerUser = 40
                    }
                }
            };

            return View(subscriptions);
        }
    }
}