using Microsoft.EntityFrameworkCore;
using LoanManagementSystem.Data;
using LoanManagementSystem.DTOs;
using LoanManagementSystem.Interfaces;
using LoanManagementSystem.Models;
using System.Security.Cryptography;
using System.Text;

namespace LoanManagementSystem.Services
{
    public class ProfileService : IProfileService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProfileService> _logger;

        public ProfileService(ApplicationDbContext context, ILogger<ProfileService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ResponseDto> GetProfileAsync(int userId)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserId == userId);

                if (user == null)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "User not found"
                    };
                }

                var profileData = new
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
                    user.EmploymentType,
                    user.CreditScore,
                    user.Role,
                    user.CreatedOn
                };

                return new ResponseDto
                {
                    IsSuccess = true,
                    Data = profileData
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting profile for user {UserId}", userId);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error loading profile: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> UpdateProfileAsync(int userId, UpdateProfileDto dto)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "User not found"
                    };
                }

                if (!string.IsNullOrWhiteSpace(dto.FirstName))
                    user.FirstName = dto.FirstName;

                if (!string.IsNullOrWhiteSpace(dto.LastName))
                    user.LastName = dto.LastName;

                if (!string.IsNullOrWhiteSpace(dto.PhoneNumber))
                    user.PhoneNumber = dto.PhoneNumber;

                if (!string.IsNullOrWhiteSpace(dto.Address))
                    user.Address = dto.Address;

                if (!string.IsNullOrWhiteSpace(dto.City))
                    user.City = dto.City;

                if (!string.IsNullOrWhiteSpace(dto.State))
                    user.State = dto.State;

                if (!string.IsNullOrWhiteSpace(dto.ZipCode))
                    user.ZipCode = dto.ZipCode;

                user.UpdatedOn = DateTime.Now;
                user.UpdatedBy = userId;

                await _context.SaveChangesAsync();

                var updatedProfile = await GetProfileAsync(userId);

                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = "Profile updated successfully",
                    Data = updatedProfile.Data
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile for user {UserId}", userId);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error updating profile: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> ChangePasswordAsync(ChangePasswordDto dto)
        {
            try
            {
                var user = await _context.Users.FindAsync(dto.UserId);
                if (user == null)
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "User not found"
                    };
                }

                if (!VerifyPassword(dto.OldPassword, user.Password))
                {
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Current password is incorrect"
                    };
                }

                user.Password = HashPassword(dto.NewPassword);
                user.UpdatedOn = DateTime.Now;
                user.UpdatedBy = dto.UserId;

                await _context.SaveChangesAsync();

                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = "Password changed successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password for user {UserId}", dto.UserId);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error changing password: {ex.Message}"
                };
            }
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        private bool VerifyPassword(string inputPassword, string storedHash)
        {
            var hashOfInput = HashPassword(inputPassword);
            return hashOfInput == storedHash;
        }
    }
}