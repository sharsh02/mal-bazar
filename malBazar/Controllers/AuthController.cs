using malBazar.Interfaces;
using malBazarLib.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace malBazar.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<BaseResponseDto<string>> Login( AuthRequest request)
        {

                return await _authService.CheckUser(request);
        }

        [HttpPost("register")]
        public async Task<BaseResponseDto> Register(AuthRequest request)
        {

            return await _authService.Register(request);
        }
    }
}
