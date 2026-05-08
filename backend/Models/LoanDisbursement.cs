using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagementSystem.Models
{
    public class LoanDisbursement : CommonEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DisbursementId { get; set; }

        [Required]
        public int ApplicationId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DisbursedAmount { get; set; }

        [Required]
        public DateTime DisbursementDate { get; set; }

        public string DisbursementMethod { get; set; } = "BankTransfer"; 

        public string BankName { get; set; } = string.Empty;

        public string AccountNumber { get; set; } = string.Empty;

        public string IfscCode { get; set; } = string.Empty;

        public string TransactionReference { get; set; } = string.Empty;

        public string? Remarks { get; set; }

        [ForeignKey("ApplicationId")]
        public virtual LoanApplication? LoanApplication { get; set; }
    }
}