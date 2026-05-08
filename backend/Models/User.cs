using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using LoanManagementSystem.Models;  // For CommonEntity

namespace LoanManagementSystem.Models
{
    public class User : CommonEntity
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [JsonIgnore]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "varchar(15)")]
        public string CNICNumber { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal MonthlyIncome { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExistingEMI { get; set; }

        public string EmploymentType { get; set; } = string.Empty;
        public int CreditScore { get; set; }
        public string Role { get; set; } = "Customer";

        // Navigation properties
        public virtual ICollection<LoanApplication> LoanApplications { get; set; } = new List<LoanApplication>();
        public virtual ICollection<LoanApprovalWorkflow> Approvals { get; set; } = new List<LoanApprovalWorkflow>();
    }
}