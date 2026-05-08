namespace LoanManagementSystem.DTOs
{
    public class LoanApprovalDto
    {
        public int ApplicationId { get; set; }
        public string Action { get; set; } = string.Empty; 
        public string Comments { get; set; } = string.Empty;
    }
}