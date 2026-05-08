using System.ComponentModel.DataAnnotations;

namespace LoanManagementSystem.DTOs
{
    public class UpdateProfileDto
    {
        [StringLength(50)]
        public string? FirstName { get; set; }

        [StringLength(50)]
        public string? LastName { get; set; }

        [Phone]
        [RegularExpression(@"^(03\d{2}-\d{7}|\+92-3\d{2}-\d{7}|03\d{10})$",
            ErrorMessage = "Invalid Pakistan phone number format")]
        public string? PhoneNumber { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        [StringLength(50)]
        public string? City { get; set; }

        [StringLength(50)]
        public string? State { get; set; }

        [StringLength(10)]
        public string? ZipCode { get; set; }
    }

}