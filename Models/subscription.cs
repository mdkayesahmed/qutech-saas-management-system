using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KayesAhmed_Lab2.Models
{
    public class Subscription
    {
        [Key]
        public int SubscriptionId { get; set; }

        [Required(ErrorMessage = "Business name is required.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Business name must contain 2 to 100 characters.")]
        [Display(Name = "Business Name")]
        public string BusinessName { get; set; } = string.Empty;

        [Range(1, 100,
            ErrorMessage = "Number of users must be between 1 and 100.")]
        [Display(Name = "Number of Users")]
        public int NumberOfUsers { get; set; } = 1;

        [Required(ErrorMessage = "Subscription status is required.")]
        [RegularExpression("^(Active|Pending|Cancelled)$",
            ErrorMessage = "Choose Active, Pending or Cancelled.")]
        public string Status { get; set; } = "Active";

        [Required(ErrorMessage = "Start date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a customer.")]
        [Display(Name = "Customer")]
        public int CustomerId { get; set; }

        public Customer? Customer { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a subscription plan.")]
        [Display(Name = "Subscription Plan")]
        public int SubscriptionPlanId { get; set; }

        public SubscriptionPlan? SubscriptionPlan { get; set; }

        // Many-to-many relationship through SubscriptionModule.
        public List<SubscriptionModule> SubscriptionModules { get; set; }
            = new List<SubscriptionModule>();

        // One subscription can generate multiple invoices.
        public List<Invoice> Invoices { get; set; }
            = new List<Invoice>();
    }
}