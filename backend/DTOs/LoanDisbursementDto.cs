namespace LoanManagementSystem.DTOs
{
    public class LoanDisbursementDto
    {
        public int ApplicationId { get; set; }
        public decimal DisbursedAmount { get; set; }
        public string DisbursementMethod { get; set; } = "BankTransfer";
        public string BankName { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string IfscCode { get; set; } = string.Empty;
        public string TransactionReference { get; set; } = string.Empty;
        public string? Remarks { get; set; }
    }
}