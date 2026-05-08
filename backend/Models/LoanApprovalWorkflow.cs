using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagementSystem.Models
{
    public class LoanApprovalWorkflow : CommonEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int WorkflowId { get; set; }

        [Required]
        public int ApplicationId { get; set; }

        [Required]
        public int VerifierId { get; set; }

        public int? ApproverId { get; set; }

        [Required]
        public string VerificationLevel { get; set; } = string.Empty; 

        [Required]
        public string Status { get; set; } = "Pending"; 

        public string? Comments { get; set; }

        public DateTime? ActionDate { get; set; }

        [ForeignKey("ApplicationId")]
        public virtual LoanApplication? LoanApplication { get; set; }

        [ForeignKey("VerifierId")]
        public virtual User? Verifier { get; set; }

        [ForeignKey("ApproverId")]
        public virtual User? Approver { get; set; }
    }
}