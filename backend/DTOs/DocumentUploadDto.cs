namespace LoanManagementSystem.DTOs
{
    public class DocumentUploadDto
    {
        public int ApplicationId { get; set; }
        public string DocumentType { get; set; } = string.Empty;
        public IFormFile File { get; set; } = null!;
    }
}