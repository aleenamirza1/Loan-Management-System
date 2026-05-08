using LoanManagementSystem.DTOs;

namespace LoanManagementSystem.Interfaces
{
    public interface IProfileService
    {
        Task<ResponseDto> GetProfileAsync(int userId);
        Task<ResponseDto> UpdateProfileAsync(int userId, UpdateProfileDto dto);
        Task<ResponseDto> ChangePasswordAsync(ChangePasswordDto dto);
    }
}