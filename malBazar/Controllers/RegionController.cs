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

        public RegionController(IInfomationService informationService)
        {
            _informationService = informationService;
        }

        [HttpGet]
        public async Task<BaseResponseDto> GetRegions()
        {
            var regions = await _informationService.GetRegionList();
            return regions;
        }
    }
}
