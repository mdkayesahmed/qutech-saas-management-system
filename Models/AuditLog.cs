using System;
using System.ComponentModel.DataAnnotations;

namespace KayesAhmed_Lab2.Models
{
    public class AuditLog
    {
        public int AuditLogId { get; set; }

        [Required(ErrorMessage = "Administrator name is required.")]
        public string AdministratorName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Action is required.")]
        public string Action { get; set; } = string.Empty;

        [Required(ErrorMessage = "Details are required.")]
        public string Details { get; set; } = string.Empty;

        public DateTime ActionDate { get; set; } = DateTime.Now;
    }
}