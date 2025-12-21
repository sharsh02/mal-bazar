using malBazar.Dtos;
using malBazar.Interfaces;
using malBazarLib.Dtos;
using malBazarLib.Entities;

namespace malBazar.Services
{
    public class AdminService : IAdminService
    {
		private readonly DatabaseContext _dbContext;

        public AdminService(DatabaseContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<BaseResponseDto> CreateRegion(CreateRegionDto request) 
        {
			try
			{
				Region region = new Region
				{
					Name = request.Name
				};
				await _dbContext.Regions.AddAsync(region);
				await _dbContext.SaveChangesAsync();
            }
			catch (Exception ex)
			{
                return new BaseResponseDto
                {
                    Code = 500,
                    Message = $"Error creating region: {ex.Message}"
                };
            }
            return new BaseResponseDto
            {
                Code = 200,
                Message = "Region created successfully"
            };
        }
    }
}
