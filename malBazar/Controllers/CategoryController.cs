using malBazar.Interfaces;
using malBazarLib.Dtos;
using malBazarLib.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace malBazar.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IInfomationService _informationService;

        public CategoryController(IInfomationService informationService)
        {
            _informationService = informationService;
        }

        [HttpGet]
        public async Task<BaseResponseDto> GetCategories()
        {
            var categories = await _informationService.GetCategoryList();
            return categories;
        }




    }
}
