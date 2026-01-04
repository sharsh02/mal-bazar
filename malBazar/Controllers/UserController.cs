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
        private readonly IAuthService _authService;
        public UserController(IInfomationService informationService, IAuthService authService)
        {
            _informationService = informationService;
            _authService = authService;
        }

        [HttpGet("favorites")]
        public async Task<BaseResponseDto> GetFavoritesList(int userId) 
        {
            return await _informationService.GetFavoritesList(userId);
        }
        [HttpPost("delete")]
        public async Task<BaseResponseDto> DeleteUser(int userId)
        {
            return await _authService.DeleteUser(userId);
        }
    }
}
