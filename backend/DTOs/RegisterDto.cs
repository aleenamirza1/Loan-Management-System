using System.ComponentModel.DataAnnotations;

namespace LoanManagementSystem.DTOs
{
    public class RegisterDto
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Phone]
        [RegularExpression(@"^(03\d{2}-\d{7}|\+92-3\d{2}-\d{7}|03\d{10})$",
            ErrorMessage = "Invalid Pakistan phone number format")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^\d{5}-\d{7}-\d{1}$",
            ErrorMessage = "Invalid CNIC format. Use: 12345-1234567-1")]
        public string CNICNumber { get; set; } = string.Empty;

        [Required]
        [Range(0, double.MaxValue)]
        public decimal MonthlyIncome { get; set; }

        [Required]
        public string EmploymentType { get; set; } = string.Empty;
    }
}