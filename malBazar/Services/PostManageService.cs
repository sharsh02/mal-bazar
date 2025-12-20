using malBazar.Dtos;
using malBazar.Interfaces;
using malBazarLib.Dtos;
using malBazarLib.Entities;
using Microsoft.EntityFrameworkCore;

namespace malBazar.Services
{
    public class PostManageService : IPostManageService
    {
        private readonly ILogger<PostManageService> _logger;
        private readonly DatabaseContext _dbContext
            ;

        public PostManageService(DatabaseContext dbContext, ILogger<PostManageService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<BaseResponseDto> CreatePost(CreateSalePostDto request) 
        {

            using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                var post = new SalePost
                {
                    UserId = request.UserId,
                    RegionId = request.RegionId,
                    CategoryId = request.CategoryId,
                    Age = request.Age,
                    Description = request.Description,
                    Price = request.Price,
                    Currency = request.Currency
                };

                _dbContext.SalePosts.Add(post);
                await _dbContext.SaveChangesAsync();

                string postFolder = Path.Combine("wwwroot", "SalePost", post.Id.ToString());
                Directory.CreateDirectory(postFolder);

                if (request.Images != null && request.Images.Count > 0)
                {
                    foreach (var img in request.Images)
                    {
                        string fileName = $"{Guid.NewGuid()}{Path.GetExtension(img.FileName)}";
                        string filePath = Path.Combine(postFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await img.CopyToAsync(stream);
                        }

                        string imageUrl = $"/SalePost/{post.Id}/{fileName}";

                        _dbContext.SalePostImages.Add(new SalePostImage
                        {
                            SalePostId = post.Id,
                            ImageUrl = imageUrl
                        });
                    }

                    await _dbContext.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                return new BaseResponseDto
                {
                    Code = 200,
                    Message = "Post created successfully"
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new BaseResponseDto
                {
                    Code = 500,
                    Message = $"Error creating post: {ex.Message}"
                };
            }
        }
    }
}
