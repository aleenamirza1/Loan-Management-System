namespace LoanManagementSystem.DTOs
{
    public class CollectionReportDto
    {
        public string Period { get; set; } = string.Empty;
        public decimal TotalCollection { get; set; }
        public int TotalTransactions { get; set; }
        public decimal CollectionEfficiency { get; set; }
        public List<CollectionDetailDto> Details { get; set; } = new List<CollectionDetailDto>();
    }
}