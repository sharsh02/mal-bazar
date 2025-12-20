using malBazar.Dtos;
using malBazarLib.Dtos;

namespace malBazar.Interfaces
{
    public interface IPostManageService
    {
        Task<BaseResponseDto> CreatePost(CreateSalePostDto request);
    }
}
