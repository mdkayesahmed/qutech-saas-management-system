using Microsoft.AspNetCore.Mvc;
using KayesAhmed_Lab2.Models;
using System.Collections.Generic;

namespace KayesAhmed_Lab2.Controllers
{
    public class PlansController : Controller
    {
        public IActionResult Index()
        {
            // Dummy subscription plans
            List<SubscriptionPlan> plans = new List<SubscriptionPlan>
            {
                new SubscriptionPlan
                {
                    SubscriptionPlanId = 1,
                    PlanName = "Startup",
                    PricePerUser = 10,
                    Description = "Ideal for small businesses."
                },

                new SubscriptionPlan
                {
                    SubscriptionPlanId = 2,
                    PlanName = "Standard",
                    PricePerUser = 20,
                    Description = "Perfect for growing businesses."
                },

                new SubscriptionPlan
                {
                    SubscriptionPlanId = 3,
                    PlanName = "Premium",
                    PricePerUser = 30,
                    Description = "Advanced features for larger teams."
                },

                new SubscriptionPlan
                {
                    SubscriptionPlanId = 4,
                    PlanName = "Enterprise",
                    PricePerUser = 40,
                    Description = "Complete solution for enterprises."
                }
            };

            return View(plans);
        }
    }
}