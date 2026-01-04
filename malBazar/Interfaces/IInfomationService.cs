using malBazarLib.Dtos;
using malBazarLib.Entities;

namespace malBazar.Interfaces
{
    public interface IInfomationService
    {
        Task<BaseResponseDto> GetCategoryList();
        Task<BaseResponseDto> GetRegionList();
        Task<BaseResponseDto> GetPostList();
        Task<BaseResponseDto> GetFavoritesList(int userId);
        Task<BaseResponseDto<List<SalePost>>> GetPostsByUser(int userId);

    }
}
