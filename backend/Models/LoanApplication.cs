using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata;
using LoanManagementSystem.Models;

namespace LoanManagementSystem.Models
{
    public class LoanApplication : CommonEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ApplicationId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int LoanTypeId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal LoanAmount { get; set; }

        [Required]
        public int LoanTermMonths { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal InterestRate { get; set; }

        [Required]
        public string InterestType { get; set; } = "Fixed"; 

        [Required]
        public string ApplicationStatus { get; set; } = "Pending"; 

        public int? CreditScore { get; set; }

        public bool IsEligible { get; set; }

        public string? Remarks { get; set; }

        public DateTime ApplicationDate { get; set; }

        public DateTime? ApprovalDate { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [ForeignKey("LoanTypeId")]
        public virtual LoanType? LoanType { get; set; }

        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
        public virtual ICollection<LoanApprovalWorkflow> ApprovalWorkflows { get; set; } = new List<LoanApprovalWorkflow>();
        public virtual LoanDisbursement? LoanDisbursement { get; set; }
        public virtual ICollection<EMISchedule> EMISchedules { get; set; } = new List<EMISchedule>();

        public LoanApplication()
        {
            ApplicationDate = DateTime.Now;
        }
    }


}