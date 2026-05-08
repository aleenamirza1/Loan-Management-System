namespace LoanManagementSystem.DTOs
{
    public class NPATrackingDto
    {
        public int ApplicationId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal LoanAmount { get; set; }
        public decimal OverdueAmount { get; set; }
        public int OverdueDays { get; set; }
        public string NPACategory { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}