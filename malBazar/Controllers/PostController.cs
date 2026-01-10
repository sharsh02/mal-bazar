using malBazar.Dtos;
using malBazar.Interfaces;
using malBazar.Services;
using malBazarLib.Dtos;
using malBazarLib.Enum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace malBazar.Controllers
{
    [Route("api/[controller]")]

    [ApiController]
    public class PostController : Controller
    {
        private readonly IPostManageService _postManageService;
        private readonly IInfomationService _informationService;

        public PostController(IPostManageService postManageService, IInfomationService informationService)
        {
            _postManageService = postManageService;
            _informationService = informationService;
        }

        [HttpPost("create")]
        [Authorize]
        public async Task<BaseResponseDto> Create(CreateSalePostDto request)
        {
            return await _postManageService.CreatePost(request);
        }
        [HttpGet]
        public async Task<BaseResponseDto> GetSalePosts()
        {
            var salePosts = await _informationService.GetPostList();
            return salePosts;
        }

        [HttpPost("SetFavorite")]
        [Authorize]
        public async Task<BaseResponseDto> SetFavorite(SetFavoriteRequest request)
        {
            return await _postManageService.SetFavorite(request);
        }
        [HttpPost("RemoveFavorite")]
        [Authorize]
        public async Task<BaseResponseDto> RemovePostFromFavorites(SetFavoriteRequest request)
        {
            return await _postManageService.RemovePostFromFavorites(request);
        }
        [HttpGet("GetPostsByUser")]
        [Authorize]
        public async Task<BaseResponseDto> GetPostsByUser(int userId)
        {
            return await _informationService.GetPostsByUser(userId);
        }
        [HttpPost("RemovePost")]
        [Authorize]
        public async Task<BaseResponseDto> RemovePost(ChengeStatusDto request) 
        {
            return await _postManageService.ChangePostStatus(request.postId, request.userId, SalePostStatus.Deleted);
        }
        
        [HttpPost("SuspendPost")]
        [Authorize]
        public async Task<BaseResponseDto> SuspendPost(ChengeStatusDto request)
        {
            return await _postManageService.ChangePostStatus(request.postId, request.userId, SalePostStatus.Suspended);
        }
        [HttpPost("ActivatePost")]
        [Authorize]
        public async Task<BaseResponseDto> ActivatePost(ChengeStatusDto request)
        {
            return await _postManageService.ChangePostStatus(request.postId, request.userId, SalePostStatus.Active);
        }
        [HttpPost("EditPost")]
        [Authorize]
        public async Task<BaseResponseDto> EditPost(EditSalePostRequest request)
        {
            return await _postManageService.EditPost(request);
        }
    }
}
