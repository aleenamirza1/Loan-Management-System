using Microsoft.EntityFrameworkCore;
using LoanManagementSystem.Data;
using LoanManagementSystem.DTOs;
using LoanManagementSystem.Interfaces;
using LoanManagementSystem.Models;

namespace LoanManagementSystem.Services
{
    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AdminService> _logger;

        public AdminService(ApplicationDbContext context, ILogger<AdminService> logger)
        {
            _context = context;
            _logger = logger;
        }
        #region

        public async Task<ResponseDto> GetAllApplicationsAsync(
     string? search = null,
     string? status = null,
     int? page = 1,
     int? pageSize = 10)
        {
            try
            {
                var query = _context.LoanApplications
                    .Include(la => la.User)
                    .Include(la => la.LoanType)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(la =>
                        (la.LoanType != null && la.LoanType.LoanTypeName.Contains(search)) ||
                        (la.User != null && (la.User.FirstName + " " + la.User.LastName).Contains(search)) ||
                        (la.User != null && la.User.FirstName.Contains(search)) ||
                        (la.User != null && la.User.LastName.Contains(search)) ||
                        la.ApplicationId.ToString().Contains(search));
                }

                if (!string.IsNullOrWhiteSpace(status) && status != "All")
                {
                    query = query.Where(la => la.ApplicationStatus == status);
                }

                var totalCount = await query.CountAsync();

                var applications = await query
                    .OrderByDescending(la => la.ApplicationDate)
                    .Skip(((page ?? 1) - 1) * (pageSize ?? 10))
                    .Take(pageSize ?? 10)
                    .Select(la => new
                    {
                        la.ApplicationId,
                        CustomerName = la.User != null ? (la.User.FirstName + " " + la.User.LastName).Trim() : "",
                        CustomerPhone = la.User != null ? la.User.PhoneNumber : "",
                        LoanTypeName = la.LoanType != null ? la.LoanType.LoanTypeName : "",
                        la.LoanAmount,
                        la.LoanTermMonths,
                        la.InterestRate,
                        Status = la.ApplicationStatus,
                        la.ApplicationDate,
                        la.ApprovalDate
                    })
                    .ToListAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = new
                    {
                        TotalCount = totalCount,
                        Page = page,
                        PageSize = pageSize,
                        Applications = applications
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all applications");
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error retrieving applications: {ex.Message}"
                };
            }
        }

        /// Get pending applications count
        public async Task<ResponseDto> GetPendingApplicationsCountAsync()
        {
            try
            {
                var count = await _context.LoanApplications
                    .CountAsync(la => la.ApplicationStatus == "Pending");

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = count
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting pending applications count");
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error retrieving pending count: {ex.Message}"
                };
            }
        }

        /// Process loan application approval/rejection
        public async Task<ResponseDto> ProcessApprovalAsync(AdminApprovalDto dto)
        {
            try
            {
                var application = await _context.LoanApplications
                    .FirstOrDefaultAsync(la => la.ApplicationId == dto.ApplicationId);

                if (application == null)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Application not found"
                    };
                }

                application.ApplicationStatus = dto.Action;
                application.UpdatedOn = DateTime.Now;

                if (dto.Action == "Approved")
                {
                    application.ApprovalDate = DateTime.Now;
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("Application {ApplicationId} {Action} by admin",
                    dto.ApplicationId, dto.Action);

                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = $"Application {dto.Action.ToLower()} successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing approval for application {ApplicationId}", dto.ApplicationId);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error processing approval: {ex.Message}"
                };
            }
        }

#endregion

        #region Loan Type Management
        public async Task<ResponseDto> GetAllLoanTypes()
        {
            try
            {
                var loanTypes = await _context.LoanTypes
                    .OrderBy(lt => lt.LoanTypeName)
                    .Select(lt => new
                    {
                        lt.LoanTypeId,
                        lt.LoanTypeName,
                        lt.Description,
                        lt.BaseInterestRate,
                        lt.MinInterestRate,
                        lt.MaxInterestRate,
                        lt.MinLoanTermMonths,
                        lt.MaxLoanTermMonths,
                        lt.MinLoanAmount,
                        lt.MaxLoanAmount,
                        lt.IsActive,
                        lt.CreatedOn,
                        TotalApplications = _context.LoanApplications.Count(la => la.LoanTypeId == lt.LoanTypeId)
                    })
                    .ToListAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = loanTypes
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all loan types");
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error retrieving loan types: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> GetLoanTypeById(int id)
        {
            try
            {
                var loanType = await _context.LoanTypes
                    .FirstOrDefaultAsync(lt => lt.LoanTypeId == id);

                if (loanType == null)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Loan type not found"
                    };
                }

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = loanType
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting loan type by ID: {Id}", id);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error retrieving loan type: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> AddLoanType(LoanType loanType)
        {
            try
            {
                var existing = await _context.LoanTypes
                    .FirstOrDefaultAsync(lt => lt.LoanTypeName.ToLower() == loanType.LoanTypeName.ToLower());

                if (existing != null)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Loan type with this name already exists"
                    };
                }

                if (loanType.MinInterestRate > loanType.MaxInterestRate)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Minimum interest rate cannot be greater than maximum interest rate"
                    };
                }

                if (loanType.BaseInterestRate < loanType.MinInterestRate ||
                    loanType.BaseInterestRate > loanType.MaxInterestRate)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Base interest rate must be between min and max interest rates"
                    };
                }

                if (loanType.MinLoanAmount > loanType.MaxLoanAmount)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Minimum loan amount cannot be greater than maximum loan amount"
                    };
                }

                if (loanType.MinLoanTermMonths > loanType.MaxLoanTermMonths)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Minimum loan term cannot be greater than maximum loan term"
                    };
                }

                loanType.CreatedOn = DateTime.Now;
                loanType.IsActive = true;

                await _context.LoanTypes.AddAsync(loanType);
                await _context.SaveChangesAsync();

                _logger.LogInformation("New loan type added: {LoanTypeName}", loanType.LoanTypeName);

                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = "Loan type added successfully",
                    Data = loanType
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding loan type");
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error adding loan type: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> UpdateLoanType(int id, LoanType loanType)
        {
            try
            {
                var existingLoanType = await _context.LoanTypes.FindAsync(id);
                if (existingLoanType == null)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Loan type not found"
                    };
                }

                if (existingLoanType.LoanTypeName != loanType.LoanTypeName)
                {
                    var nameExists = await _context.LoanTypes
                        .AnyAsync(lt => lt.LoanTypeName.ToLower() == loanType.LoanTypeName.ToLower()
                                     && lt.LoanTypeId != id);

                    if (nameExists)
                    {
                        return new ResponseDto
                        {
                            IsSuccess = false,
                            Message = "Another loan type with this name already exists"
                        };
                    }
                }

                if (loanType.MinInterestRate > loanType.MaxInterestRate)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Minimum interest rate cannot be greater than maximum interest rate"
                    };
                }

                if (loanType.BaseInterestRate < loanType.MinInterestRate ||
                    loanType.BaseInterestRate > loanType.MaxInterestRate)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Base interest rate must be between min and max interest rates"
                    };
                }

                existingLoanType.LoanTypeName = loanType.LoanTypeName;
                existingLoanType.Description = loanType.Description;
                existingLoanType.BaseInterestRate = loanType.BaseInterestRate;
                existingLoanType.MinInterestRate = loanType.MinInterestRate;
                existingLoanType.MaxInterestRate = loanType.MaxInterestRate;
                existingLoanType.MinLoanTermMonths = loanType.MinLoanTermMonths;
                existingLoanType.MaxLoanTermMonths = loanType.MaxLoanTermMonths;
                existingLoanType.MinLoanAmount = loanType.MinLoanAmount;
                existingLoanType.MaxLoanAmount = loanType.MaxLoanAmount;
                existingLoanType.IsActive = loanType.IsActive;
                existingLoanType.UpdatedOn = DateTime.Now;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Loan type updated: {LoanTypeName}", loanType.LoanTypeName);

                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = "Loan type updated successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating loan type: {Id}", id);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error updating loan type: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> DeleteLoanType(int id)
        {
            try
            {
                var loanType = await _context.LoanTypes.FindAsync(id);
                if (loanType == null)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Loan type not found"
                    };
                }

                var hasApplications = await _context.LoanApplications
                    .AnyAsync(la => la.LoanTypeId == id);

                if (hasApplications)
                {
                    loanType.IsActive = false;
                    loanType.UpdatedOn = DateTime.Now;

                    _logger.LogInformation("Loan type deactivated (soft delete): {LoanTypeName}", loanType.LoanTypeName);
                }
                else
                {
                    _context.LoanTypes.Remove(loanType);
                    _logger.LogInformation("Loan type deleted: {LoanTypeName}", loanType.LoanTypeName);
                }

                await _context.SaveChangesAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = hasApplications ? "Loan type deactivated successfully" : "Loan type deleted successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting loan type: {Id}", id);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error deleting loan type: {ex.Message}"
                };
            }
        }
        #endregion

        #region User Management
        public async Task<ResponseDto> GetAllUsersAsync(
    string? search = null,
    string? role = null,
    int? page = 1,
    int? pageSize = 10)
        {
            try
            {
                var query = _context.Users.AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(u =>
                        u.FirstName.Contains(search) ||
                        u.LastName.Contains(search) ||
                        u.Email.Contains(search) ||
                        u.PhoneNumber.Contains(search) ||
                        u.CNICNumber.Contains(search));
                }

                if (!string.IsNullOrWhiteSpace(role) && role != "All")
                {
                    query = query.Where(u => u.Role == role);
                }

                var totalCount = await query.CountAsync();

                var users = await query
                    .OrderByDescending(u => u.CreatedOn)
                    .Skip(((page ?? 1) - 1) * (pageSize ?? 10))
                    .Take(pageSize ?? 10)
                    .Select(u => new
                    {
                        u.UserId,
                        u.FirstName,
                        u.LastName,
                        u.Email,
                        u.PhoneNumber,
                        u.CNICNumber,
                        u.Role,
                        u.CreditScore,
                        u.CreatedOn
                    })
                    .ToListAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = new
                    {
                        TotalCount = totalCount,
                        Page = page,
                        PageSize = pageSize,
                        Users = users
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all users");
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error retrieving users: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> GetUserById(int id)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.LoanApplications)
                        .ThenInclude(la => la.LoanType)
                    .Include(u => u.LoanApplications)
                        .ThenInclude(la => la.EMISchedules)
                    .FirstOrDefaultAsync(u => u.UserId == id);

                if (user == null)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "User not found"
                    };
                }

                var userData = new
                {
                    user.UserId,
                    user.FirstName,
                    user.LastName,
                    user.Email,
                    user.PhoneNumber,
                    user.Address,
                    user.City,
                    user.State,
                    user.ZipCode,
                    user.CNICNumber,
                    user.MonthlyIncome,
                    user.ExistingEMI,
                    user.EmploymentType,
                    user.CreditScore,
                    user.Role,
                    user.CreatedOn,
                    LoanApplications = user.LoanApplications.Select(la => new
                    {
                        la.ApplicationId,
                        LoanType = la.LoanType?.LoanTypeName,
                        la.LoanAmount,
                        la.InterestRate,
                        la.LoanTermMonths,
                        la.ApplicationStatus,
                        la.ApplicationDate,
                        la.ApprovalDate,
                        EMIProgress = new
                        {
                            TotalEMIs = la.EMISchedules.Count,
                            PaidEMIs = la.EMISchedules.Count(e => e.PaymentStatus == "Paid"),
                            PendingEMIs = la.EMISchedules.Count(e => e.PaymentStatus == "Pending"),
                            OverdueEMIs = la.EMISchedules.Count(e => e.PaymentStatus == "Overdue"),
                            TotalPaid = la.EMISchedules.Where(e => e.PaymentStatus == "Paid").Sum(e => e.PaidAmount),
                            TotalOutstanding = la.EMISchedules.Where(e => e.PaymentStatus != "Paid").Sum(e => e.TotalAmount)
                        }
                    }),
                    Statistics = new
                    {
                        TotalApplications = user.LoanApplications.Count,
                        ApprovedApplications = user.LoanApplications.Count(la => la.ApplicationStatus == "Approved"),
                        RejectedApplications = user.LoanApplications.Count(la => la.ApplicationStatus == "Rejected"),
                        DisbursedLoans = user.LoanApplications.Count(la => la.ApplicationStatus == "Disbursed"),
                        TotalLoanAmount = user.LoanApplications.Sum(la => la.LoanAmount),
                        DefaultRate = CalculateDefaultRate(user.LoanApplications)
                    }
                };

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = userData
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by ID: {Id}", id);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error retrieving user: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> UpdateUserRole(int id, string role)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "User not found"
                    };
                }

                var validRoles = new[] { "Customer","Admin" };
                if (!validRoles.Contains(role))
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Invalid role. Must be one of: Customer, Admin"
                    };
                }

                user.Role = role;
                user.UpdatedOn = DateTime.Now;
                await _context.SaveChangesAsync();

                _logger.LogInformation("User role updated: UserId {UserId}, New Role {Role}", id, role);

                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = $"User role updated to {role} successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user role: {Id}", id);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error updating user role: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> UpdateUserStatus(int id, bool isActive)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "User not found"
                    };
                }

            
                user.UpdatedOn = DateTime.Now;
                await _context.SaveChangesAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = isActive ? "User activated successfully" : "User deactivated successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user status: {Id}", id);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error updating user status: {ex.Message}"
                };
            }
        }
        #endregion

        #region Document Verification
        public async Task<ResponseDto> GetPendingDocumentsAsync(
     string? search = null,
     string? documentType = null,
     int? page = 1,
     int? pageSize = 10)
        {
            try
            {
                var query = _context.Documents
                    .Include(d => d.LoanApplication)
                        .ThenInclude(la => la.User)
                    .Where(d => !d.IsVerified)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(d =>
                        (d.LoanApplication.User != null && d.LoanApplication.User.FirstName.Contains(search)) ||
                        (d.LoanApplication.User != null && d.LoanApplication.User.LastName.Contains(search)) ||
                        d.DocumentName.Contains(search));
                }

                if (!string.IsNullOrWhiteSpace(documentType) && documentType != "All")
                {
                    query = query.Where(d => d.DocumentType == documentType);
                }

                var totalCount = await query.CountAsync();

                var documents = await query
                    .OrderBy(d => d.UploadDate)
                    .Skip(((page ?? 1) - 1) * (pageSize ?? 10))
                    .Take(pageSize ?? 10)
                    .Select(d => new
                    {
                        d.DocumentId,
                        d.DocumentType,
                        d.DocumentName,
                        d.FileExtension,
                        d.FileSize,
                        d.UploadDate,
                        ApplicationId = d.LoanApplication != null ? d.LoanApplication.ApplicationId : 0,
                        ApplicationAmount = d.LoanApplication != null ? d.LoanApplication.LoanAmount : 0,
                        CustomerId = d.LoanApplication != null && d.LoanApplication.User != null ? d.LoanApplication.User.UserId : 0,
                        CustomerName = d.LoanApplication != null && d.LoanApplication.User != null
                            ? $"{d.LoanApplication.User.FirstName} {d.LoanApplication.User.LastName}" : "",
                        CustomerPhone = d.LoanApplication != null && d.LoanApplication.User != null
                            ? d.LoanApplication.User.PhoneNumber : ""
                    })
                    .ToListAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = new
                    {
                        TotalCount = totalCount,
                        Page = page,
                        PageSize = pageSize,
                        Documents = documents
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting pending documents");
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error retrieving pending documents: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> GetDocumentById(int documentId)
        {
            try
            {
                var document = await _context.Documents
                    .Include(d => d.LoanApplication)
                        .ThenInclude(la => la.User)
                    .FirstOrDefaultAsync(d => d.DocumentId == documentId);

                if (document == null)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Document not found"
                    };
                }

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = document
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting document by ID: {Id}", documentId);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error retrieving document: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> VerifyDocument(int documentId, bool isVerified, int adminId)
        {
            try
            {
                var document = await _context.Documents
                    .Include(d => d.LoanApplication)
                    .FirstOrDefaultAsync(d => d.DocumentId == documentId);

                if (document == null)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Document not found"
                    };
                }

                document.IsVerified = isVerified;
                document.VerificationDate = DateTime.Now;
                document.VerifiedBy = adminId;
                document.UpdatedOn = DateTime.Now;
                document.UpdatedBy = adminId;

                await _context.SaveChangesAsync();

                if (document.LoanApplication != null)
                {
                    var allDocumentsVerified = await _context.Documents
                        .Where(d => d.ApplicationId == document.ApplicationId)
                        .AllAsync(d => d.IsVerified);

                    if (allDocumentsVerified)
                    {
                        _logger.LogInformation("All documents verified for application: {ApplicationId}",
                            document.ApplicationId);
                    }
                }

                _logger.LogInformation("Document {DocumentId} verified status: {IsVerified} by admin {AdminId}",
                    documentId, isVerified, adminId);

                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = isVerified ? "Document verified successfully" : "Document rejected"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying document: {Id}", documentId);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error verifying document: {ex.Message}"
                };
            }
        }
        #endregion

        #region Loan Disbursement
        public async Task<ResponseDto> GetApprovedLoansAsync(
     string? search = null,
     int? page = 1,
     int? pageSize = 10)
        {
            try
            {
                var query = _context.LoanApplications
                    .Include(la => la.User)
                    .Include(la => la.LoanType)
                    .Where(la => la.ApplicationStatus == "Approved" && la.LoanDisbursement == null)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(la =>
                        (la.User != null && la.User.FirstName.Contains(search)) ||
                        (la.User != null && la.User.LastName.Contains(search)) ||
                        la.ApplicationId.ToString().Contains(search));
                }

                var totalCount = await query.CountAsync();

                var loans = await query
                    .OrderBy(la => la.ApprovalDate)
                    .Skip(((page ?? 1) - 1) * (pageSize ?? 10))
                    .Take(pageSize ?? 10)
                    .Select(la => new
                    {
                        la.ApplicationId,
                        CustomerId = la.User != null ? la.User.UserId : 0,
                        CustomerName = la.User != null ? $"{la.User.FirstName} {la.User.LastName}" : "",
                        CustomerPhone = la.User != null ? la.User.PhoneNumber : "",
                        LoanType = la.LoanType != null ? la.LoanType.LoanTypeName : "",
                        la.LoanAmount,
                        la.InterestRate,
                        la.LoanTermMonths,
                        la.ApprovalDate,
                        la.CreditScore,
                        DocumentsVerified = _context.Documents
                            .Where(d => d.ApplicationId == la.ApplicationId)
                            .All(d => d.IsVerified)
                    })
                    .ToListAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = new
                    {
                        TotalCount = totalCount,
                        Page = page,
                        PageSize = pageSize,
                        Loans = loans
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting approved loans");
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error retrieving approved loans: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> GetDisbursedLoansAsync(
            string? search = null,
            int? page = 1,
            int? pageSize = 10)
        {
            try
            {
                var query = _context.LoanApplications
                    .Include(la => la.User)
                    .Include(la => la.LoanType)
                    .Include(la => la.LoanDisbursement)
                    .Where(la => la.ApplicationStatus == "Disbursed")
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(la =>
                        (la.User != null && la.User.FirstName.Contains(search)) ||
                        (la.User != null && la.User.LastName.Contains(search)) ||
                        la.ApplicationId.ToString().Contains(search));
                }

                var totalCount = await query.CountAsync();

                var loans = await query
                    .OrderByDescending(la => la.LoanDisbursement != null ? la.LoanDisbursement.DisbursementDate : la.UpdatedOn)
                    .Skip(((page ?? 1) - 1) * (pageSize ?? 10))
                    .Take(pageSize ?? 10)
                    .Select(la => new
                    {
                        la.ApplicationId,
                        CustomerName = la.User != null ? $"{la.User.FirstName} {la.User.LastName}" : "",
                        LoanType = la.LoanType != null ? la.LoanType.LoanTypeName : "",
                        la.LoanAmount,
                        la.InterestRate,
                        DisbursedAmount = la.LoanDisbursement != null ? la.LoanDisbursement.DisbursedAmount : 0,
                        DisbursementDate = la.LoanDisbursement != null ? la.LoanDisbursement.DisbursementDate : (DateTime?)null,
                        DisbursementMethod = la.LoanDisbursement != null ? la.LoanDisbursement.DisbursementMethod : "",
                        TransactionReference = la.LoanDisbursement != null ? la.LoanDisbursement.TransactionReference : "",
                        TotalEMIs = la.EMISchedules.Count,
                        PaidEMIs = la.EMISchedules.Count(e => e.PaymentStatus == "Paid")
                    })
                    .ToListAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = new
                    {
                        TotalCount = totalCount,
                        Page = page,
                        PageSize = pageSize,
                        Loans = loans
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting disbursed loans");
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error retrieving disbursed loans: {ex.Message}"
                };
            }
        }
        public async Task<ResponseDto> DisburseLoan(LoanDisbursementDto dto, int adminId)
        {
            try
            {
                var application = await _context.LoanApplications
                    .Include(la => la.LoanType)
                    .FirstOrDefaultAsync(la => la.ApplicationId == dto.ApplicationId);

                if (application == null)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Loan application not found"
                    };
                }

                if (application.ApplicationStatus != "Approved")
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = $"Loan is not approved for disbursement. Current status: {application.ApplicationStatus}"
                    };
                }

                if (application.LoanDisbursement != null)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Loan has already been disbursed"
                    };
                }

                if (dto.DisbursedAmount > application.LoanAmount)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = $"Disbursed amount cannot exceed loan amount of {application.LoanAmount:C}"
                    };
                }

                var disbursement = new LoanDisbursement
                {
                    ApplicationId = dto.ApplicationId,
                    DisbursedAmount = dto.DisbursedAmount,
                    DisbursementDate = DateTime.Now,
                    DisbursementMethod = dto.DisbursementMethod,
                    BankName = dto.BankName,
                    AccountNumber = dto.AccountNumber,
                    IfscCode = dto.IfscCode,
                    TransactionReference = dto.TransactionReference,
                    Remarks = dto.Remarks,
                    CreatedBy = adminId,
                    CreatedOn = DateTime.Now
                };

                await _context.LoanDisbursements.AddAsync(disbursement);

                application.ApplicationStatus = "Disbursed";
                application.UpdatedOn = DateTime.Now;
                application.UpdatedBy = adminId;

                await GenerateEMISchedule(application, dto.DisbursedAmount, adminId);

                await _context.SaveChangesAsync();

                _logger.LogInformation("Loan disbursed: Application {ApplicationId}, Amount {Amount}, By Admin {AdminId}",
                    dto.ApplicationId, dto.DisbursedAmount, adminId);

                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = "Loan disbursed successfully",
                    Data = new
                    {
                        disbursement.DisbursementId,
                        disbursement.DisbursementDate,
                        disbursement.DisbursedAmount,
                        disbursement.TransactionReference
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error disbursing loan for application: {ApplicationId}", dto.ApplicationId);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error disbursing loan: {ex.Message}"
                };
            }
        }
        #endregion

        #region Reports
        public async Task<ResponseDto> GetLoanSummaryReport()
        {
            try
            {
                var now = DateTime.Now;
                var startOfMonth = new DateTime(now.Year, now.Month, 1);
                var startOfYear = new DateTime(now.Year, 1, 1);

                var summary = new
                {
                    TotalApplications = await _context.LoanApplications.CountAsync(),
                    PendingApplications = await _context.LoanApplications.CountAsync(la => la.ApplicationStatus == "Pending"),
                    ApprovedApplications = await _context.LoanApplications.CountAsync(la => la.ApplicationStatus == "Approved"),
                    RejectedApplications = await _context.LoanApplications.CountAsync(la => la.ApplicationStatus == "Rejected"),
                    DisbursedApplications = await _context.LoanApplications.CountAsync(la => la.ApplicationStatus == "Disbursed"),

                    TotalLoanAmountRequested = await _context.LoanApplications.SumAsync(la => la.LoanAmount),
                    TotalDisbursedAmount = await _context.LoanDisbursements.SumAsync(ld => ld.DisbursedAmount),
                    TotalCollection = await _context.EMISchedules
                        .Where(e => e.PaymentStatus == "Paid")
                        .SumAsync(e => e.PaidAmount ?? 0),
                    TotalOutstanding = await _context.EMISchedules
                        .Where(e => e.PaymentStatus != "Paid")
                        .SumAsync(e => e.TotalAmount),

                    MonthToDateApplications = await _context.LoanApplications
                        .CountAsync(la => la.ApplicationDate >= startOfMonth),
                    MonthToDateDisbursements = await _context.LoanDisbursements
                        .Where(ld => ld.DisbursementDate >= startOfMonth)
                        .SumAsync(ld => ld.DisbursedAmount),
                    MonthToDateCollections = await _context.EMISchedules
                        .Where(e => e.PaymentDate >= startOfMonth && e.PaymentStatus == "Paid")
                        .SumAsync(e => e.PaidAmount ?? 0),

                    YearToDateApplications = await _context.LoanApplications
                        .CountAsync(la => la.ApplicationDate >= startOfYear),
                    YearToDateDisbursements = await _context.LoanDisbursements
                        .Where(ld => ld.DisbursementDate >= startOfYear)
                        .SumAsync(ld => ld.DisbursedAmount),
                    YearToDateCollections = await _context.EMISchedules
                        .Where(e => e.PaymentDate >= startOfYear && e.PaymentStatus == "Paid")
                        .SumAsync(e => e.PaidAmount ?? 0),

                    ActiveNPACount = await _context.NPATrackings
                        .CountAsync(n => n.Status == "Active"),
                    TotalNPAAmount = await _context.NPATrackings
                        .Where(n => n.Status == "Active")
                        .SumAsync(n => n.OverdueAmount),

                    ApprovalRate = await CalculateApprovalRate(),
                    CollectionEfficiency = await CalculateCollectionEfficiency(startOfMonth, now),
                    NPARatio = await CalculateNPARatio()
                };

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = summary
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating loan summary report");
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error generating report: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> GetLoanTypeBreakdown()
        {
            try
            {
                var breakdown = await _context.LoanTypes
                    .Where(lt => lt.IsActive)
                    .Select(lt => new
                    {
                        lt.LoanTypeId,
                        lt.LoanTypeName,
                        ApplicationCount = _context.LoanApplications.Count(la => la.LoanTypeId == lt.LoanTypeId),
                        ApprovedCount = _context.LoanApplications.Count(la => la.LoanTypeId == lt.LoanTypeId &&
                                                                               la.ApplicationStatus == "Approved"),
                        DisbursedCount = _context.LoanApplications.Count(la => la.LoanTypeId == lt.LoanTypeId &&
                                                                                la.ApplicationStatus == "Disbursed"),
                        TotalAmountRequested = _context.LoanApplications
                            .Where(la => la.LoanTypeId == lt.LoanTypeId)
                            .Sum(la => la.LoanAmount),
                        TotalAmountDisbursed = _context.LoanDisbursements
                            .Where(ld => ld.LoanApplication != null && ld.LoanApplication.LoanTypeId == lt.LoanTypeId)
                            .Sum(ld => ld.DisbursedAmount),
                        AverageInterestRate = _context.LoanApplications
                            .Where(la => la.LoanTypeId == lt.LoanTypeId)
                            .Average(la => la.InterestRate),
                        DefaultCount = _context.LoanApplications
                            .Count(la => la.LoanTypeId == lt.LoanTypeId &&
                                         la.EMISchedules.Any(e => e.PaymentStatus == "Overdue")),
                        SuccessRate = CalculateSuccessRate(lt.LoanTypeId)
                    })
                    .ToListAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = breakdown
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating loan type breakdown");
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error generating breakdown: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> GetUserRegistrationReport(DateTime startDate, DateTime endDate)
        {
            try
            {
                var start = startDate.Date; 
                var end = endDate.Date.AddDays(1).AddSeconds(-1); 

                Console.WriteLine($"Searching users from {start} to {end}");

                var allUsers = await _context.Users
                    .Select(u => new { u.UserId, u.Email, u.CreatedOn })
                    .ToListAsync();

                Console.WriteLine($"Total users in DB: {allUsers.Count}");
                foreach (var u in allUsers)
                {
                    Console.WriteLine($"User {u.Email}: CreatedOn = {u.CreatedOn}");
                }

                var users = await _context.Users
                    .Where(u => u.CreatedOn >= start && u.CreatedOn <= end)
                    .OrderBy(u => u.CreatedOn)
                    .Select(u => new UserReportDto
                    {
                        UserId = u.UserId,
                        FullName = u.FirstName + " " + u.LastName,
                        Email = u.Email,
                        PhoneNumber = u.PhoneNumber,
                        RegistrationDate = u.CreatedOn ?? DateTime.MinValue,
                        TotalApplications = _context.LoanApplications.Count(la => la.UserId == u.UserId),
                        TotalLoanAmount = _context.LoanApplications.Where(la => la.UserId == u.UserId).Sum(la => la.LoanAmount),
                        ActiveLoans = _context.LoanApplications.Count(la => la.UserId == u.UserId &&
                            (la.ApplicationStatus == "Approved" || la.ApplicationStatus == "Disbursed")),
                        CreditScoreCategory = u.CreditScore >= 750 ? "Excellent" :
                                             u.CreditScore >= 700 ? "Good" :
                                             u.CreditScore >= 650 ? "Fair" :
                                             u.CreditScore >= 600 ? "Poor" : "Very Poor"
                    })
                    .ToListAsync();

                var summary = new
                {
                    TotalRegistrations = users.Count,
                    PeriodStart = startDate,
                    PeriodEnd = endDate,
                    AverageCreditScore = users.Any() ? users.Average(u => (double?)u.TotalApplications) ?? 0 : 0,
                    Registrations = users
                };

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = summary
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating user registration report");
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error generating report: {ex.Message}"
                };
            }
        }

        private static string GetCreditScoreCategoryStatic(int score)
        {
            if (score >= 750) return "Excellent";
            if (score >= 700) return "Good";
            if (score >= 650) return "Fair";
            if (score >= 600) return "Poor";
            return "Very Poor";
        }



        public async Task<ResponseDto> GetMonthlyPerformanceReport(int year, int month)
        {
            try
            {
                var startDate = new DateTime(year, month, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);

                var newApplications = await _context.LoanApplications
                    .CountAsync(la => la.ApplicationDate >= startDate && la.ApplicationDate <= endDate);

                var processedApplications = await _context.LoanApplications
                    .CountAsync(la => la.UpdatedOn >= startDate && la.UpdatedOn <= endDate
                                 && la.ApplicationStatus != "Pending");

                var approvedApplications = await _context.LoanApplications
                    .CountAsync(la => la.ApprovalDate >= startDate && la.ApprovalDate <= endDate);

                var rejectedApplications = await _context.LoanApplications
                    .CountAsync(la => la.ApplicationStatus == "Rejected"
                                 && la.UpdatedOn >= startDate && la.UpdatedOn <= endDate);

                var totalDisbursement = await _context.LoanDisbursements
                    .Where(ld => ld.DisbursementDate >= startDate && ld.DisbursementDate <= endDate)
                    .SumAsync(ld => ld.DisbursedAmount);

                var totalCollection = await _context.EMISchedules
                    .Where(e => e.PaymentDate >= startDate && e.PaymentDate <= endDate
                             && e.PaymentStatus == "Paid")
                    .SumAsync(e => e.PaidAmount ?? 0);

                var newNPAs = await _context.NPATrackings
                    .CountAsync(n => n.NPAStartDate >= startDate && n.NPAStartDate <= endDate);

                var staffPerformance = await GetStaffPerformance(startDate, endDate);

                var report = new PerformanceReportDto
                {
                    Period = startDate.ToString("MMMM yyyy"),
                    NewApplications = newApplications,
                    ProcessedApplications = processedApplications,
                    ApprovedApplications = approvedApplications,
                    RejectedApplications = rejectedApplications,
                    TotalDisbursement = totalDisbursement,
                    TotalCollection = totalCollection,
                    NewNPAs = newNPAs,
                    StaffPerformance = staffPerformance
                };

                if (report.NewApplications > 0)
                {
                    report.ApprovalRate = (decimal)report.ApprovedApplications / report.NewApplications * 100;
                }

                var totalDue = await _context.EMISchedules
                    .Where(e => e.DueDate >= startDate && e.DueDate <= endDate)
                    .SumAsync(e => e.TotalAmount);

                if (totalDue > 0)
                {
                    report.CollectionEfficiency = report.TotalCollection / totalDue * 100;
                }

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = report
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating monthly performance report for {Year}-{Month}", year, month);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error generating report: {ex.Message}"
                };
            }
        }
        #endregion

        #region Dashboard
        public async Task<ResponseDto> GetDashboardStats(int activityPage = 1, int activityPageSize = 5)
        {
            try
            {
                var stats = new DashboardStatsDto
                {
                    TotalUsers = await _context.Users.CountAsync(),
                    TotalApplications = await _context.LoanApplications.CountAsync(),
                    PendingApplications = await _context.LoanApplications.CountAsync(la => la.ApplicationStatus == "Pending"),
                    ApprovedApplications = await _context.LoanApplications.CountAsync(la => la.ApplicationStatus == "Approved"),
                    RejectedApplications = await _context.LoanApplications.CountAsync(la => la.ApplicationStatus == "Rejected"),
                    DisbursedLoans = await _context.LoanApplications.CountAsync(la => la.ApplicationStatus == "Disbursed"),
                    TotalLoanAmount = await _context.LoanApplications.SumAsync(la => la.LoanAmount),
                    TotalDisbursedAmount = await _context.LoanDisbursements.SumAsync(ld => ld.DisbursedAmount),
                    TotalCollection = await _context.EMISchedules.Where(e => e.PaymentStatus == "Paid").SumAsync(e => e.PaidAmount ?? 0),
                    TotalOutstanding = await _context.EMISchedules.Where(e => e.PaymentStatus != "Paid").SumAsync(e => e.TotalAmount),
                    ActiveNPACount = await _context.NPATrackings.CountAsync(n => n.Status == "Active"),
                    MonthlyTrends = await GetMonthlyTrends()
                };

                var allActivities = new List<RecentActivityDto>();

                allActivities.AddRange(await _context.LoanApplications
                    .Include(la => la.User)
                    .Select(la => new RecentActivityDto
                    {
                        ActivityType = "New Application",
                        Description = $"Loan application for {la.LoanAmount:C}",
                        ActivityDate = la.CreatedOn ?? DateTime.MinValue,
                        UserName = la.User != null ? $"{la.User.FirstName} {la.User.LastName}" : ""
                    }).ToListAsync());

                allActivities.AddRange(await _context.LoanDisbursements
                    .Include(ld => ld.LoanApplication.User)
                    .Select(ld => new RecentActivityDto
                    {
                        ActivityType = "Loan Disbursed",
                        Description = $"Disbursed {ld.DisbursedAmount:C}",
                        ActivityDate = ld.CreatedOn ?? DateTime.MinValue,
                        UserName = ld.LoanApplication.User != null
                            ? $"{ld.LoanApplication.User.FirstName} {ld.LoanApplication.User.LastName}" : ""
                    }).ToListAsync());

                allActivities.AddRange(await _context.Users
                    .Select(u => new RecentActivityDto
                    {
                        ActivityType = "New Registration",
                        Description = "New user registered",
                        ActivityDate = u.CreatedOn ?? DateTime.MinValue,
                        UserName = $"{u.FirstName} {u.LastName}"
                    }).ToListAsync());

                var sorted = allActivities.OrderByDescending(a => a.ActivityDate).ToList();
                var total = sorted.Count;
                var paged = sorted.Skip((activityPage - 1) * activityPageSize).Take(activityPageSize).ToList();

                stats.RecentActivities = paged;
                stats.RecentActivitiesTotalCount = total;
                stats.RecentActivitiesPage = activityPage;
                stats.RecentActivitiesPageSize = activityPageSize;

                return new ResponseDto { IsSuccess = true, Data = stats };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dashboard stats");
                return new ResponseDto { IsSuccess = false, Message = ex.Message };
            }
        }
        #endregion

        #region NPA Management
        public async Task<ResponseDto> GetNPAListAsync(
      string? search = null,
      string? category = null,
      int? page = 1,
      int? pageSize = 10)
        {
            try
            {
                var query = _context.NPATrackings
                    .Include(n => n.LoanApplication)
                        .ThenInclude(la => la.User)
                    .Where(n => n.Status == "Active")
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(n =>
                        (n.LoanApplication.User != null &&
                         (n.LoanApplication.User.FirstName + " " + n.LoanApplication.User.LastName).Contains(search)) ||
                        (n.LoanApplication.User != null && n.LoanApplication.User.FirstName.Contains(search)) ||
                        (n.LoanApplication.User != null && n.LoanApplication.User.LastName.Contains(search)) ||
                        n.ApplicationId.ToString().Contains(search));
                }

                if (!string.IsNullOrWhiteSpace(category) && category != "All")
                {
                    query = query.Where(n => n.NPACategory == category);
                }

                var totalCount = await query.CountAsync();

                var npaList = await query
                    .OrderByDescending(n => n.NPAStartDate)
                    .Skip(((page ?? 1) - 1) * (pageSize ?? 10))
                    .Take(pageSize ?? 10)
                    .Select(n => new
                    {
                        n.NPAId,
                        n.ApplicationId,
                        CustomerName = n.LoanApplication != null && n.LoanApplication.User != null
                            ? n.LoanApplication.User.FirstName + " " + n.LoanApplication.User.LastName
                            : "",
                        CustomerPhone = n.LoanApplication != null && n.LoanApplication.User != null
                            ? n.LoanApplication.User.PhoneNumber
                            : "",
                        LoanAmount = n.LoanApplication != null ? n.LoanApplication.LoanAmount : 0,
                        n.OverdueAmount,
                        n.OverdueDays,
                        n.NPACategory,
                        n.NPAStartDate,
                        n.Status,
                        n.Remarks
                    })
                    .ToListAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = new
                    {
                        TotalCount = totalCount,
                        Page = page,
                        PageSize = pageSize,
                        NpaRecords = npaList
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting NPA list");
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error retrieving NPA list: {ex.Message}"
                };
            }
        }
        public async Task<ResponseDto> UpdateNPAStatus(int npaId, string status, string remarks)
        {
            try
            {
                var npa = await _context.NPATrackings.FindAsync(npaId);
                if (npa == null)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "NPA record not found"
                    };
                }

                npa.Status = status;
                npa.Remarks = remarks;
                if (status == "Recovered" || status == "WriteOff")
                {
                    npa.NPAEndDate = DateTime.Now;
                }
                npa.UpdatedOn = DateTime.Now;

                await _context.SaveChangesAsync();

                _logger.LogInformation("NPA {NPAId} status updated to {Status}", npaId, status);

                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = $"NPA status updated to {status}"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating NPA status: {Id}", npaId);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error updating NPA status: {ex.Message}"
                };
            }
        }
        #endregion

        #region System Configuration
        public async Task<ResponseDto> GetSystemSettings()
        {
            try
            {
                var settings = new Dictionary<string, object>
                {
                    { "CreditScoreMinThreshold", 600 },
                    { "MaxEMIToIncomeRatio", 0.5m },
                    { "NPADaysThreshold", 90 },
                    { "AutoNPATracking", true },
                    { "InterestRateCaching", true },
                    { "DocumentSizeLimitMB", 10 },
                    { "AllowedDocumentTypes", new[] { "PDF", "JPEG", "PNG" } },
                    { "EnableEmailNotifications", true },
                    { "EnableSMSNotifications", false },
                    { "BusinessDaysForApproval", 5 }
                };

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = settings
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting system settings");
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error retrieving system settings: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> UpdateSystemSettings(Dictionary<string, string> settings)
        {
            try
            {
               

                _logger.LogInformation("System settings updated");

                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = "System settings updated successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating system settings");
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error updating system settings: {ex.Message}"
                };
            }
        }
        #endregion

        #region Private Helper Methods
        private async Task GenerateEMISchedule(LoanApplication application, decimal disbursedAmount, int adminId)
        {
            var monthlyRate = application.InterestRate / 12 / 100;
            var emi = disbursedAmount * monthlyRate * (decimal)Math.Pow(1 + (double)monthlyRate, application.LoanTermMonths) /
                     (decimal)(Math.Pow(1 + (double)monthlyRate, application.LoanTermMonths) - 1);

            decimal balance = disbursedAmount;
            DateTime startDate = DateTime.Now.AddMonths(1);

            for (int i = 1; i <= application.LoanTermMonths; i++)
            {
                decimal interestForMonth = balance * monthlyRate;
                decimal principalForMonth = emi - interestForMonth;
                balance -= principalForMonth;

                var emiSchedule = new EMISchedule
                {
                    ApplicationId = application.ApplicationId,
                    EMINumber = i,
                    DueDate = startDate.AddMonths(i - 1),
                    PrincipalAmount = principalForMonth,
                    InterestAmount = interestForMonth,
                    TotalAmount = emi,
                    PaymentStatus = "Pending",
                    CreatedBy = adminId,
                    CreatedOn = DateTime.Now
                };

                await _context.EMISchedules.AddAsync(emiSchedule);
            }
        }

        private async Task<decimal> CalculateApprovalRate()
        {
            var total = await _context.LoanApplications.CountAsync();
            if (total == 0) return 0;

            var approved = await _context.LoanApplications
                .CountAsync(la => la.ApplicationStatus == "Approved" || la.ApplicationStatus == "Disbursed");

            return (decimal)approved / total * 100;
        }

        private async Task<decimal> CalculateCollectionEfficiency(DateTime startDate, DateTime endDate)
        {
            var totalDue = await _context.EMISchedules
                .Where(e => e.DueDate >= startDate && e.DueDate <= endDate)
                .SumAsync(e => e.TotalAmount);

            if (totalDue == 0) return 100;

            var totalCollected = await _context.EMISchedules
                .Where(e => e.PaymentDate >= startDate && e.PaymentDate <= endDate && e.PaymentStatus == "Paid")
                .SumAsync(e => e.PaidAmount ?? 0);

            return (totalCollected / totalDue) * 100;
        }

        private async Task<decimal> CalculateNPARatio()
        {
            var totalOutstanding = await _context.EMISchedules
                .Where(e => e.PaymentStatus != "Paid")
                .SumAsync(e => e.TotalAmount);

            if (totalOutstanding == 0) return 0;

            var npaAmount = await _context.NPATrackings
                .Where(n => n.Status == "Active")
                .SumAsync(n => n.OverdueAmount);

            return (npaAmount / totalOutstanding) * 100;
        }

        private decimal CalculateDefaultRate(ICollection<LoanApplication> applications)
        {
            if (applications == null || !applications.Any()) return 0;

            var defaultedLoans = applications.Count(la =>
                la.EMISchedules.Any(e => e.PaymentStatus == "Overdue"));

            return (decimal)defaultedLoans / applications.Count * 100;
        }

        private string GetCreditScoreCategory(int score)
        {
            return score >= 750 ? "Excellent" :
                   score >= 700 ? "Good" :
                   score >= 650 ? "Fair" :
                   score >= 600 ? "Poor" : "Very Poor";
        }

        private decimal CalculateSuccessRate(int loanTypeId)
        {
            var total = _context.LoanApplications.Count(la => la.LoanTypeId == loanTypeId);
            if (total == 0) return 0;

            var successful = _context.LoanApplications
                .Count(la => la.LoanTypeId == loanTypeId &&
                            (la.ApplicationStatus == "Disbursed" ||
                             la.EMISchedules.All(e => e.PaymentStatus == "Paid")));

            return (decimal)successful / total * 100;
        }

        private async Task<List<RecentActivityDto>> GetRecentActivities(int page, int pageSize)
        {
            var activities = new List<RecentActivityDto>();

            var recentApps = await _context.LoanApplications
                .Include(la => la.User)
                .OrderByDescending(la => la.CreatedOn)
                .Select(la => new RecentActivityDto
                {
                    ActivityType = "New Application",
                    Description = $"Loan application for {la.LoanAmount:C}",
                    ActivityDate = la.CreatedOn ?? DateTime.MinValue,
                    UserName = la.User != null ? $"{la.User.FirstName} {la.User.LastName}" : ""
                })
                .ToListAsync();

            var recentDisbursements = await _context.LoanDisbursements
                .Include(ld => ld.LoanApplication)
                    .ThenInclude(la => la.User)
                .OrderByDescending(ld => ld.CreatedOn)
                .Select(ld => new RecentActivityDto
                {
                    ActivityType = "Loan Disbursed",
                    Description = $"Disbursed {ld.DisbursedAmount:C}",
                    ActivityDate = ld.CreatedOn ?? DateTime.MinValue,
                    UserName = ld.LoanApplication != null && ld.LoanApplication.User != null
                        ? $"{ld.LoanApplication.User.FirstName} {ld.LoanApplication.User.LastName}" : ""
                })
                .ToListAsync();

            var recentRegistrations = await _context.Users
                .OrderByDescending(u => u.CreatedOn)
                .Select(u => new RecentActivityDto
                {
                    ActivityType = "New Registration",
                    Description = "New user registered",
                    ActivityDate = u.CreatedOn ?? DateTime.MinValue,
                    UserName = $"{u.FirstName} {u.LastName}"
                })
                .ToListAsync();

            activities.AddRange(recentApps);
            activities.AddRange(recentDisbursements);
            activities.AddRange(recentRegistrations);

            var sortedActivities = activities
                .OrderByDescending(a => a.ActivityDate)
                .ToList();

            return sortedActivities;
        }

        private async Task<List<MonthlyTrendDto>> GetMonthlyTrends()
        {
            var trends = new List<MonthlyTrendDto>();
            var now = DateTime.Now;

            for (int i = 5; i >= 0; i--)
            {
                var month = now.AddMonths(-i);
                var startOfMonth = new DateTime(month.Year, month.Month, 1);
                var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

                trends.Add(new MonthlyTrendDto
                {
                    Month = month.ToString("MMM yyyy"),
                    Applications = await _context.LoanApplications
                        .CountAsync(la => la.ApplicationDate >= startOfMonth && la.ApplicationDate <= endOfMonth),
                    LoanAmount = await _context.LoanApplications
                        .Where(la => la.ApplicationDate >= startOfMonth && la.ApplicationDate <= endOfMonth)
                        .SumAsync(la => la.LoanAmount),
                    Approvals = await _context.LoanApplications
                        .CountAsync(la => la.ApprovalDate >= startOfMonth && la.ApprovalDate <= endOfMonth),
                    Disbursements = await _context.LoanDisbursements
                        .Where(ld => ld.DisbursementDate >= startOfMonth && ld.DisbursementDate <= endOfMonth)
                        .SumAsync(ld => ld.DisbursedAmount),
                    Collections = await _context.EMISchedules
                        .Where(e => e.PaymentDate >= startOfMonth && e.PaymentDate <= endOfMonth && e.PaymentStatus == "Paid")
                        .SumAsync(e => e.PaidAmount ?? 0)
                });
            }

            return trends;
        }

        private async Task<List<StaffPerformanceDto>> GetStaffPerformance(DateTime startDate, DateTime endDate)
        {
            var users = await _context.Users
                .Where(u => u.Role == "Verifier" || u.Role == "Approver")
                .ToListAsync();

            var staffPerformance = new List<StaffPerformanceDto>();

            foreach (var user in users)
            {
                var workflows = await _context.LoanApprovalWorkflows
                    .Where(w => (w.VerifierId == user.UserId || w.ApproverId == user.UserId) &&
                               w.CreatedOn >= startDate && w.CreatedOn <= endDate)
                    .ToListAsync();

                var processed = workflows.Where(w => w.VerifierId == user.UserId && w.ActionDate != null).ToList();
                var approved = workflows.Where(w => w.ApproverId == user.UserId && w.Status == "Approved" && w.ActionDate != null).ToList();
                var rejected = workflows.Where(w => w.ApproverId == user.UserId && w.Status == "Rejected" && w.ActionDate != null).ToList();

                double avgHours = 0;
                if (processed.Any())
                {
                    avgHours = processed.Average(w => (w.ActionDate!.Value - w.CreatedOn!.Value).TotalHours);
                }

                staffPerformance.Add(new StaffPerformanceDto
                {
                    StaffName = $"{user.FirstName} {user.LastName}",
                    Role = user.Role,
                    ApplicationsProcessed = processed.Count,
                    ApprovalsDone = approved.Count,
                    RejectionsDone = rejected.Count,
                    AverageProcessingTime = (decimal)avgHours
                });
            }

            return staffPerformance.OrderByDescending(s => s.ApplicationsProcessed).ToList();
        }

        private decimal CalculateAverageProcessingTime(int userId, DateTime startDate, DateTime endDate)
        {
            var workflows = _context.LoanApprovalWorkflows
                .Where(w => (w.VerifierId == userId || w.ApproverId == userId) &&
                           w.CreatedOn >= startDate && w.CreatedOn <= endDate &&
                           w.ActionDate != null)
                .ToList();

            if (!workflows.Any()) return 0;

            var totalHours = workflows
                .Sum(w => (w.ActionDate!.Value - w.CreatedOn!.Value).TotalHours);

            return (decimal)(totalHours / workflows.Count);
        }
        #endregion
    }
}