using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KayesAhmed_Lab2.Models
{
    public class SubscriptionPlan
    {
        [Key]
        public int SubscriptionPlanId { get; set; }

        [Required(ErrorMessage = "Plan name is required.")]
        [StringLength(50, MinimumLength = 3,
            ErrorMessage = "Plan name must contain 3 to 50 characters.")]
        [Display(Name = "Plan Name")]
        public string PlanName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Plan price is required.")]
        [Range(typeof(decimal), "0.01", "10000",
            ErrorMessage = "Price must be between $0.01 and $10,000.")]
        [Display(Name = "Monthly Price Per User")]
        [DataType(DataType.Currency)]
        public decimal PricePerUser { get; set; }

        [StringLength(200,
            ErrorMessage = "Description cannot exceed 200 characters.")]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        // One plan can be used by multiple subscriptions.
        public List<Subscription> Subscriptions { get; set; }
            = new List<Subscription>();
    }
}