
using System;
using System.ComponentModel.DataAnnotations;

namespace KayesAhmed_Lab2.Models
{
    public class Invoice
    {
        public int InvoiceId { get; set; }

        [Required(ErrorMessage = "Invoice number is required.")]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Range(0.01, 1000000,
            ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }

        public DateTime IssueDate { get; set; } = DateTime.Now;

        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(14);

        [Required(ErrorMessage = "Payment status is required.")]
        public string PaymentStatus { get; set; } = "Pending";

        public int SubscriptionId { get; set; }

        public Subscription? Subscription { get; set; }
    }
}