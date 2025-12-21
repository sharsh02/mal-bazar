using malBazar.Dtos;
using malBazar.Interfaces;
using malBazarLib.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace malBazar.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class RegionController : ControllerBase
    {
        private readonly IInfomationService _informationService;
        private readonly IAdminService _adminService;

        public RegionController(IInfomationService informationService, IAdminService adminService)
        {
            _informationService = informationService;
            _adminService = adminService;
        }

        [HttpGet]
        public async Task<BaseResponseDto> GetRegions()
        {
            var regions = await _informationService.GetRegionList();
            return regions;
        }
        [HttpPost]
        public async Task<BaseResponseDto> CreateRegion(CreateRegionDto request) 
        {
            return await _adminService.CreateRegion(request);
        }
    }
}
