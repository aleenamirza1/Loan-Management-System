namespace LoanManagementSystem.DTOs
{
    public class StaffPerformanceDto
    {
        public string StaffName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int ApplicationsProcessed { get; set; }
        public int ApprovalsDone { get; set; }
        public int RejectionsDone { get; set; }
        public decimal AverageProcessingTime { get; set; }
    }
}