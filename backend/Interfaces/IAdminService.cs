using LoanManagementSystem.DTOs;
using LoanManagementSystem.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LoanManagementSystem.Interfaces
{
    public interface IAdminService
    {

        // Application Management
        Task<ResponseDto> GetAllApplicationsAsync(
            string? search = null,
            string? status = null,
            int? page = 1,
            int? pageSize = 10);



        Task<ResponseDto> GetPendingApplicationsCountAsync();
        Task<ResponseDto> ProcessApprovalAsync(AdminApprovalDto dto);


        // Loan Type Management
        Task<ResponseDto> GetAllLoanTypes();
        Task<ResponseDto> GetLoanTypeById(int id);
        Task<ResponseDto> AddLoanType(LoanType loanType);
        Task<ResponseDto> UpdateLoanType(int id, LoanType loanType);
        Task<ResponseDto> DeleteLoanType(int id);

        // User Management
        Task<ResponseDto> GetAllUsersAsync(
         string? search = null,
         string? role = null,
         int? page = 1,
         int? pageSize = 10);
        Task<ResponseDto> GetUserById(int id);
        Task<ResponseDto> UpdateUserRole(int id, string role);
        Task<ResponseDto> UpdateUserStatus(int id, bool isActive);

        // Document Verification
        Task<ResponseDto> GetPendingDocumentsAsync(
               string? search = null,
               string? documentType = null,
               int? page = 1,
               int? pageSize = 10); Task<ResponseDto> VerifyDocument(int documentId, bool isVerified, int adminId);
        Task<ResponseDto> GetDocumentById(int documentId);

        // Loan Disbursement
        Task<ResponseDto> GetApprovedLoansAsync(
              string? search = null,
              int? page = 1,
              int? pageSize = 10);

        Task<ResponseDto> GetDisbursedLoansAsync(
            string? search = null,
            int? page = 1,
            int? pageSize = 10); Task<ResponseDto> DisburseLoan(LoanDisbursementDto dto, int adminId);

        // Reports
        Task<ResponseDto> GetLoanSummaryReport();
        Task<ResponseDto> GetLoanTypeBreakdown();
        Task<ResponseDto> GetUserRegistrationReport(DateTime startDate, DateTime endDate);
        Task<ResponseDto> GetMonthlyPerformanceReport(int year, int month);

        // Dashboard
        Task<ResponseDto> GetDashboardStats(int activityPage = 1, int activityPageSize = 5);

        // NPA Management
        Task<ResponseDto> GetNPAListAsync(
              string? search = null,
              string? category = null,
              int? page = 1,
              int? pageSize = 10); Task<ResponseDto> UpdateNPAStatus(int npaId, string status, string remarks);

        // System Configuration
        Task<ResponseDto> GetSystemSettings();
        Task<ResponseDto> UpdateSystemSettings(Dictionary<string, string> settings);
    }
}