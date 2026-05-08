namespace LoanManagementSystem.DTOs
{
    public class CollectionDetailDto
    {
        public int ApplicationId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public string EMIStatus { get; set; } = string.Empty;
    }
}