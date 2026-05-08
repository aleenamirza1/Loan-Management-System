namespace LoanManagementSystem.DTOs
{
    public class DashboardStatsDto
    {
        public int TotalUsers { get; set; }
        public int TotalApplications { get; set; }
        public int PendingApplications { get; set; }
        public int ApprovedApplications { get; set; }
        public int RejectedApplications { get; set; }
        public int DisbursedLoans { get; set; }
        public decimal TotalLoanAmount { get; set; }
        public decimal TotalDisbursedAmount { get; set; }
        public decimal TotalCollection { get; set; }
        public decimal TotalOutstanding { get; set; }
        public int ActiveNPACount { get; set; }
       

        public List<RecentActivityDto> RecentActivities { get; set; } = new();
        public int RecentActivitiesTotalCount { get; set; }
        public int RecentActivitiesPage { get; set; }
        public int RecentActivitiesPageSize { get; set; }
        public List<MonthlyTrendDto> MonthlyTrends { get; set; } = new();


    }
}