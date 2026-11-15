using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KayesAhmed_Lab2.Models
{
    public class Customer : Person
    {
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Business name is required.")]
        [StringLength(100, ErrorMessage = "Business name cannot exceed 100 characters.")]
        public string BusinessName { get; set; } = string.Empty;

        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        // One customer can have multiple subscriptions
        public List<Subscription> Subscriptions { get; set; }
            = new List<Subscription>();

        // One-to-one relationship
        public BillingProfile? BillingProfile { get; set; }
    }
}