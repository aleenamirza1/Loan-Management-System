using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using LoanManagementSystem.DTOs;
using LoanManagementSystem.Interfaces;
using LoanManagementSystem.Models;

namespace LoanManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(IAdminService adminService, ILogger<AdminController> logger)
        {
            _adminService = adminService;
            _logger = logger;
        }


        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            return userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;
        }


        #region Application Management

        /// Get all loan applications       

        [HttpGet("applications")]
        public async Task<IActionResult> GetAllApplications(
    [FromQuery] string? search = null,
    [FromQuery] string? status = null,
    [FromQuery] int? page = 1,
    [FromQuery] int? pageSize = 10)
        {
            var result = await _adminService.GetAllApplicationsAsync(search, status, page, pageSize);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        /// Get pending applications count

        [HttpGet("applications/pending/count")]
        public async Task<IActionResult> GetPendingApplicationsCount()
        {
            var result = await _adminService.GetPendingApplicationsCountAsync();
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        /// Process loan application approval/rejection

        [HttpPost("process-approval")]
        public async Task<IActionResult> ProcessApproval([FromBody] AdminApprovalDto dto)
        {
            var result = await _adminService.ProcessApprovalAsync(dto);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        #endregion


        #region Loan Type Management
        [HttpGet("loan-types")]
        public async Task<IActionResult> GetAllLoanTypes()
        {
            var result = await _adminService.GetAllLoanTypes();
            return Ok(result);
        }

        [HttpGet("loan-types/{id}")]
        public async Task<IActionResult> GetLoanTypeById(int id)
        {
            var result = await _adminService.GetLoanTypeById(id);
            if (result.IsSuccess)
                return Ok(result);
            return NotFound(result);
        }

        [HttpPost("loan-types")]
        public async Task<IActionResult> AddLoanType([FromBody] LoanType loanType)
        {
            var result = await _adminService.AddLoanType(loanType);
            if (result.IsSuccess)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpPut("loan-types/{id}")]
        public async Task<IActionResult> UpdateLoanType(int id, [FromBody] LoanType loanType)
        {
            var result = await _adminService.UpdateLoanType(id, loanType);
            if (result.IsSuccess)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpDelete("loan-types/{id}")]
        public async Task<IActionResult> DeleteLoanType(int id)
        {
            var result = await _adminService.DeleteLoanType(id);
            if (result.IsSuccess)
                return Ok(result);
            return BadRequest(result);
        }
        #endregion

        #region User Management
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers(
    [FromQuery] string? search = null,
    [FromQuery] string? role = null,
    [FromQuery] int? page = 1,
    [FromQuery] int? pageSize = 10)
        {
            var result = await _adminService.GetAllUsersAsync(search, role, page, pageSize);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("users/{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var result = await _adminService.GetUserById(id);
            if (result.IsSuccess)
                return Ok(result);
            return NotFound(result);
        }

        [HttpPut("users/{id}/role")]
        public async Task<IActionResult> UpdateUserRole(int id, [FromBody] string role)
        {
            var result = await _adminService.UpdateUserRole(id, role);
            if (result.IsSuccess)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpPut("users/{id}/status")]
        public async Task<IActionResult> UpdateUserStatus(int id, [FromBody] bool isActive)
        {
            var result = await _adminService.UpdateUserStatus(id, isActive);
            if (result.IsSuccess)
                return Ok(result);
            return BadRequest(result);
        }
        #endregion

        #region Document Verification
        [HttpGet("pending-documents")]
        public async Task<IActionResult> GetPendingDocuments(
     [FromQuery] string? search = null,
     [FromQuery] string? documentType = null,
     [FromQuery] int? page = 1,
     [FromQuery] int? pageSize = 10)
        {
            var result = await _adminService.GetPendingDocumentsAsync(search, documentType, page, pageSize);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("documents/{id}")]
        public async Task<IActionResult> GetDocumentById(int id)
        {
            var result = await _adminService.GetDocumentById(id);
            if (result.IsSuccess)
                return Ok(result);
            return NotFound(result);
        }

        [HttpPost("documents/{id}/verify")]
        public async Task<IActionResult> VerifyDocument(int id, [FromBody] bool isVerified)
        {
            var adminId = GetUserId();
            var result = await _adminService.VerifyDocument(id, isVerified, adminId);
            if (result.IsSuccess)
                return Ok(result);
            return BadRequest(result);
        }
        #endregion

        #region Loan Disbursement
        [HttpGet("approved-loans")]
        public async Task<IActionResult> GetApprovedLoans(
    [FromQuery] string? search = null,
    [FromQuery] int? page = 1,
    [FromQuery] int? pageSize = 10)
        {
            var result = await _adminService.GetApprovedLoansAsync(search, page, pageSize);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("disbursed-loans")]
        public async Task<IActionResult> GetDisbursedLoans(
            [FromQuery] string? search = null,
            [FromQuery] int? page = 1,
            [FromQuery] int? pageSize = 10)
        {
            var result = await _adminService.GetDisbursedLoansAsync(search, page, pageSize);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPost("disburse-loan")]
        public async Task<IActionResult> DisburseLoan([FromBody] LoanDisbursementDto dto)
        {
            var adminId = GetUserId();
            var result = await _adminService.DisburseLoan(dto, adminId);
            if (result.IsSuccess)
                return Ok(result);
            return BadRequest(result);
        }
        #endregion

        #region Reports
        [HttpGet("reports/loan-summary")]
        public async Task<IActionResult> GetLoanSummaryReport()
        {
            var result = await _adminService.GetLoanSummaryReport();
            return Ok(result);
        }

        [HttpGet("reports/loan-type-breakdown")]
        public async Task<IActionResult> GetLoanTypeBreakdown()
        {
            var result = await _adminService.GetLoanTypeBreakdown();
            return Ok(result);
        }

        [HttpGet("reports/user-registrations")]
        public async Task<IActionResult> GetUserRegistrationReport(DateTime startDate, DateTime endDate)
        {
            var result = await _adminService.GetUserRegistrationReport(startDate, endDate);
            return Ok(result);
        }

        [HttpGet("reports/monthly-performance")]
        public async Task<IActionResult> GetMonthlyPerformanceReport(int year, int month)
        {
            var result = await _adminService.GetMonthlyPerformanceReport(year, month);
            return Ok(result);
        }
        #endregion

        #region Dashboard
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStats(
     [FromQuery] int activityPage = 1,
     [FromQuery] int activityPageSize = 5)
        {
            var result = await _adminService.GetDashboardStats(activityPage, activityPageSize);
            return Ok(result);
        }
        #endregion

        #region NPA Management
        [HttpGet("npa-list")]
        public async Task<IActionResult> GetNPAList(
     [FromQuery] string? search = null,
     [FromQuery] string? category = null,
     [FromQuery] int? page = 1,
     [FromQuery] int? pageSize = 10)
        {
            var result = await _adminService.GetNPAListAsync(search, category, page, pageSize);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("npa/{id}/status")]
        public async Task<IActionResult> UpdateNPAStatus(int id, [FromBody] UpdateNPAStatusDto dto)
        {
            var result = await _adminService.UpdateNPAStatus(id, dto.Status, dto.Remarks);
            if (result.IsSuccess)
                return Ok(result);
            return BadRequest(result);
        }
        #endregion

        #region System Configuration
        [HttpGet("settings")]
        public async Task<IActionResult> GetSystemSettings()
        {
            var result = await _adminService.GetSystemSettings();
            return Ok(result);
        }

        [HttpPut("settings")]
        public async Task<IActionResult> UpdateSystemSettings([FromBody] Dictionary<string, string> settings)
        {
            var result = await _adminService.UpdateSystemSettings(settings);
            if (result.IsSuccess)
                return Ok(result);
            return BadRequest(result);
        }
        #endregion
    }
}