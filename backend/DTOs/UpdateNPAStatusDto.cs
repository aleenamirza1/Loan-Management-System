using System.ComponentModel.DataAnnotations;

namespace LoanManagementSystem.DTOs
{
    public class UpdateNPAStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;

        public string Remarks { get; set; } = string.Empty;
    }
}