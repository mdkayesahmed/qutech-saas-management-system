using System;
using System.ComponentModel.DataAnnotations;

namespace KayesAhmed_Lab2.Models
{
    public class SubscriptionModule
    {
        public int SubscriptionModuleId { get; set; }

        // Foreign key to Subscription
        [Range(1, int.MaxValue, ErrorMessage = "A valid subscription is required.")]
        public int SubscriptionId { get; set; }

        public Subscription? Subscription { get; set; }

        // Foreign key to Module
        [Range(1, int.MaxValue, ErrorMessage = "A valid module is required.")]
        public int ModuleId { get; set; }

        public Module? Module { get; set; }

        public DateTime AddedDate { get; set; } = DateTime.Now;
    }
}