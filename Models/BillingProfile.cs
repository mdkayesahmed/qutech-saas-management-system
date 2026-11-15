using System.ComponentModel.DataAnnotations;

namespace KayesAhmed_Lab2.Models
{
    public class BillingProfile
    {
        [Key]
        public int BillingProfileId { get; set; }

        [Required(ErrorMessage = "Billing address is required.")]
        [StringLength(200, ErrorMessage = "Billing address cannot exceed 200 characters.")]
        public string BillingAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Billing email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid billing email.")]
        public string BillingEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Payment method is required.")]
        public string PaymentMethod { get; set; } = string.Empty;

        // Foreign key
        public int CustomerId { get; set; }

        // Navigation property
        public Customer? Customer { get; set; }
    }
}