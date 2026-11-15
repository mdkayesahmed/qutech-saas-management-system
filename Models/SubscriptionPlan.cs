using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KayesAhmed_Lab2.Models
{
    public class SubscriptionPlan
    {
        // Unique ID for each subscription plan
        public int SubscriptionPlanId { get; set; }

        // Name of the plan
        [Required(ErrorMessage = "Plan name is required.")]
        [StringLength(50, ErrorMessage = "Plan name cannot exceed 50 characters.")]
        public string PlanName { get; set; } = string.Empty;

        // Monthly price per user
        [Range(0.01, 10000, ErrorMessage = "Price must be greater than zero.")]
        public decimal PricePerUser { get; set; }

        // Description of the plan
        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
        public string? Description { get; set; }

        // One plan can be used by many subscriptions
        public List<Subscription> Subscriptions { get; set; }
            = new List<Subscription>();
    }
}