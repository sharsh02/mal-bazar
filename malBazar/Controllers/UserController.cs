using malBazar.Interfaces;
using malBazarLib.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace malBazar.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IInfomationService _informationService;

        public UserController(IInfomationService informationService)
        {
            _informationService = informationService;
        }

        [HttpGet("favorites")]
        public async Task<BaseResponseDto> GetFavoritesList(int userId) 
        {
            return await _informationService.GetFavoritesList(userId);
        }
    }
}
