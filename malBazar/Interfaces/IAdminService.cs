using malBazar.Dtos;
using malBazarLib.Dtos;

namespace malBazar.Interfaces
{
    public interface IAdminService
    {
        Task<BaseResponseDto> CreateRegion(CreateRegionDto request);
    }
}
