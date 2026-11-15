using System.ComponentModel.DataAnnotations;

namespace KayesAhmed_Lab2.Models
{
    public class Administrator : Person
    {
        public int AdministratorId { get; set; }

        [Required(ErrorMessage = "Employee ID is required.")]
        public string EmployeeId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required.")]
        public string Department { get; set; } = string.Empty;

        public string Role { get; set; } = "Administrator";
    }
}