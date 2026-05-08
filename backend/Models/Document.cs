using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagementSystem.Models
{
    public class Document : CommonEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DocumentId { get; set; }

        [Required]
        public int ApplicationId { get; set; }

        [Required]
        public string DocumentType { get; set; } = string.Empty; 

        [Required]
        public string DocumentName { get; set; } = string.Empty;

        [Required]
        public string FilePath { get; set; } = string.Empty;

        public string FileExtension { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public DateTime UploadDate { get; set; } = DateTime.Now;

        public bool IsVerified { get; set; }

        public DateTime? VerificationDate { get; set; }

        public int? VerifiedBy { get; set; }

        [ForeignKey("ApplicationId")]
        public virtual LoanApplication? LoanApplication { get; set; }
    }
}