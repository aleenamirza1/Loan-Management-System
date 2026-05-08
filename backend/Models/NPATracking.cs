using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagementSystem.Models
{
    public class NPATracking : CommonEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int NPAId { get; set; }

        [Required]
        public int ApplicationId { get; set; }

        [Required]
        public DateTime NPAStartDate { get; set; }

        public DateTime? NPAEndDate { get; set; }

        [Required]
        public int OverdueDays { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal OverdueAmount { get; set; }

        public string NPACategory { get; set; } = "Substandard";

        public string Status { get; set; } = "Active";

        public string? Remarks { get; set; }

        [ForeignKey("ApplicationId")]
        public virtual LoanApplication? LoanApplication { get; set; }
    }
}