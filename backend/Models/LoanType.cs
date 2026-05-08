using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagementSystem.Models
{
    public class LoanType : CommonEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LoanTypeId { get; set; }

        [Required]
        public string LoanTypeName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal BaseInterestRate { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal MaxInterestRate { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal MinInterestRate { get; set; }

        [Required]
        public int MinLoanTermMonths { get; set; }

        [Required]
        public int MaxLoanTermMonths { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal MinLoanAmount { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal MaxLoanAmount { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual ICollection<LoanApplication> LoanApplications { get; set; } = new List<LoanApplication>();
    }
}