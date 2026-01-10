using malBazar.Dtos;
using malBazarLib.Dtos;
using malBazarLib.Entities;
using malBazarLib.Enum;

namespace malBazar.Interfaces
{
    public interface IPostManageService
    {
        Task<BaseResponseDto> CreatePost(CreateSalePostDto request);
        Task<BaseResponseDto> SetFavorite(SetFavoriteRequest request);
        Task<BaseResponseDto> RemovePostFromFavorites(SetFavoriteRequest request);
        Task<BaseResponseDto> ChangePostStatus(int postId, int userId, SalePostStatus status);
        Task<BaseResponseDto> EditPost(EditSalePostRequest request);
    }
}
