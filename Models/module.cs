using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KayesAhmed_Lab2.Models
{
    public class Module
    {
        public int ModuleId { get; set; }

        [Required(ErrorMessage = "Module name is required.")]
        [StringLength(100, ErrorMessage = "Module name cannot exceed 100 characters.")]
        public string ModuleName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Module description is required.")]
        [StringLength(300, ErrorMessage = "Description cannot exceed 300 characters.")]
        public string Description { get; set; } = string.Empty;

        [Range(0, 1000, ErrorMessage = "Module price must be between 0 and 1000.")]
        public decimal MonthlyPrice { get; set; }

        // Many-to-many relationship
        public List<SubscriptionModule> SubscriptionModules { get; set; }
            = new List<SubscriptionModule>();
    }
}