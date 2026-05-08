namespace LoanManagementSystem.DTOs
{
    public class PerformanceReportDto
    {
        public string Period { get; set; } = string.Empty;
        public int NewApplications { get; set; }
        public int ProcessedApplications { get; set; }
        public int ApprovedApplications { get; set; }
        public int RejectedApplications { get; set; }
        public decimal ApprovalRate { get; set; }
        public decimal TotalDisbursement { get; set; }
        public decimal TotalCollection { get; set; }
        public decimal CollectionEfficiency { get; set; }
        public int NewNPAs { get; set; }
        public List<StaffPerformanceDto> StaffPerformance { get; set; } = new();
    }
}