using malBazar.Dtos;
using malBazarLib.Dtos;
using malBazarLib.Entities;

namespace malBazar.Interfaces
{
    public interface IPostManageService
    {
        Task<BaseResponseDto> CreatePost(CreateSalePostDto request);
        Task<BaseResponseDto> SetFavorite(SetFavoriteRequest request);
        Task<BaseResponseDto> RemovePostFromFavorites(SetFavoriteRequest request);
    }
}
