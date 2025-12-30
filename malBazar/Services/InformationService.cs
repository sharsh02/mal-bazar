using malBazar.Interfaces;
using malBazarLib.Dtos;
using malBazarLib.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace malBazar.Services
{
    public class InfomationService : IInfomationService
    {
        private readonly ILogger<InfomationService> _logger;
        private readonly DatabaseContext _dbContext;
        public InfomationService(ILogger<InfomationService> logger, DatabaseContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }

        public async Task<BaseResponseDto> GetCategoryList()
        {
            try
            {
                BaseResponseDto<List<Category>> response = new BaseResponseDto<List<Category>>();
                response.Data = await _dbContext.Categories.ToListAsync();
                return response;
            }
            catch (Exception ex)
            {

                return new BaseResponseDto(500, "Internal error");
            }

        }
        public async Task<BaseResponseDto> GetRegionList()
        {
            try
            {
                BaseResponseDto<List<Region>> response = new BaseResponseDto<List<Region>>();
                response.Data = await _dbContext.Regions.ToListAsync();
                return response;
            }
            catch (Exception ex)
            {

                return new BaseResponseDto(500, "Internal error");
            }

        }
        public async Task<BaseResponseDto> GetPostList()
        {
            try
            {
                BaseResponseDto<List<SalePost>> response = new BaseResponseDto<List<SalePost>>();
                response.Data = await _dbContext.SalePosts.Include(x => x.Images).ToListAsync();
                return response;
            }
            catch (Exception ex)
            {

                return new BaseResponseDto(500, "Internal error");
            }

        }
        public async Task<BaseResponseDto> GetFavoritesList(int userId)
        {
            try
            {
                BaseResponseDto<List<SalePost>> response = new BaseResponseDto<List<SalePost>>();
                response.Data = await _dbContext.Favorites
                    .Include(x => x.SalePost)
                    .Where(x=> x.UserId == userId)
                    .Select(x=>x.SalePost)
                    .ToListAsync();
                return response;
            }
            catch (Exception ex)
            {

                return new BaseResponseDto(500, "Internal error");
            }

        }
    }
}
