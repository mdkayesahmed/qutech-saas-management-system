using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KayesAhmed_Lab2.Models
{
    public class Subscription
    {
        public int SubscriptionId { get; set; }

        [Required(ErrorMessage = "Business name is required.")]
        [StringLength(100, ErrorMessage = "Business name cannot exceed 100 characters.")]
        public string BusinessName { get; set; } = string.Empty;

        [Range(1, 100, ErrorMessage = "Number of users must be between 1 and 100.")]
        public int NumberOfUsers { get; set; }

        [Required(ErrorMessage = "Subscription status is required.")]
        public string Status { get; set; } = "Active";

        public DateTime StartDate { get; set; } = DateTime.Now;

        // Foreign key: identifies the customer
        public int CustomerId { get; set; }

        // Navigation property: subscription belongs to a customer
        public Customer? Customer { get; set; }

        // Foreign key: identifies the subscription plan
        public int SubscriptionPlanId { get; set; }

        // Navigation property: subscription uses one plan
        public SubscriptionPlan? SubscriptionPlan { get; set; }

        // One subscription can contain multiple modules
        public List<SubscriptionModule> SubscriptionModules { get; set; }
            = new List<SubscriptionModule>();
        // One subscription can generate many invoices
        public List<Invoice> Invoices { get; set; }
            = new List<Invoice>();
    }
}