using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KayesAhmed_Lab2.Models
{
    public class Customer : Person
    {
        // Primary Key
        [Key]
        public int CustomerId { get; set; }

        // Business Name Validation
        [Required(ErrorMessage = "Business name is required.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Business name must contain between 2 and 100 characters.")]
        [Display(Name = "Business Name")]
        public string BusinessName { get; set; } = string.Empty;

        // Customer Registration Date
        [Required(ErrorMessage = "Registration date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Registration Date")]
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        // One-to-Many Relationship:
        // One customer can have multiple subscriptions.
        public List<Subscription> Subscriptions { get; set; }
            = new List<Subscription>();

        // One-to-One Relationship:
        // One customer can have one billing profile.
        public BillingProfile? BillingProfile { get; set; }
    }
}