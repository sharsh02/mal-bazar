using malBazarLib.Dtos;

namespace malBazar.Interfaces
{
    public interface IAuthService
    {
        Task<BaseResponseDto<string>> CheckUser(AuthRequest request);
        Task<BaseResponseDto<string>> Register(AuthRequest request);
        Task<BaseResponseDto> DeleteUser(int userId);
    }
}
