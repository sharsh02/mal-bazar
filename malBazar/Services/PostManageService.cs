using malBazar.Dtos;
using malBazar.Interfaces;
using malBazarLib.Dtos;
using malBazarLib.Entities;
using malBazarLib.Enum;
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

                return new BaseResponseDto
                {
                    Code = 200,
                    Message = "Post created successfully"
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDto
                {
                    Code = 500,
                    Message = $"Error creating post: {ex.Message}"
                };
            }
        }
        public async Task<BaseResponseDto> SetFavorite(SetFavoriteRequest request)
        {
            try
            {
                bool isUser = _dbContext.Users.Any(x => x.Id == request.UserId);
                if (!isUser)
                {
                    return new BaseResponseDto
                    {
                        Code = 404,
                        Message = "User not found."
                    };
                }

                bool isPost = _dbContext.SalePosts.Any(x => x.Id == request.PostId && x.UserId != request.UserId);
                if (!isPost)
                {
                    return new BaseResponseDto
                    {
                        Code = 404,
                        Message = "Post not found."
                    };
                }

                bool isAlreadySetFavorite = _dbContext.Favorites.Any(x => x.UserId == request.UserId && x.PostId == request.PostId);
                if (isAlreadySetFavorite)
                {
                    return new BaseResponseDto
                    {
                        Code = 501,
                        Message = "Post is already in favorites."
                    };
                }

                await _dbContext.Favorites.AddAsync(new Favorite
                {
                    UserId = request.UserId,
                    PostId = request.PostId
                });

                await _dbContext.SaveChangesAsync();

                return new BaseResponseDto
                {
                    Code = 200,
                    Message = "Post added to favorites."
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDto
                {
                    Code = 500,
                    Message = $"Failed to add post to favorites: {ex.Message}"
                };
            }
        }

        public async Task<BaseResponseDto> RemovePostFromFavorites(SetFavoriteRequest request)
        {
            try
            {
                bool isUser = _dbContext.Users.Any(x => x.Id == request.UserId);
                if (!isUser)
                {
                    return new BaseResponseDto
                    {
                        Code = 404,
                        Message = "User not found."
                    };
                }

                bool isPost = _dbContext.SalePosts.Any(x => x.Id == request.PostId);
                if (!isPost)
                {
                    return new BaseResponseDto
                    {
                        Code = 404,
                        Message = "Post not found."
                    };
                }

                var favorite = _dbContext.Favorites
                    .FirstOrDefault(x => x.UserId == request.UserId && x.PostId == request.PostId);

                if (favorite == null)
                {
                    return new BaseResponseDto
                    {
                        Code = 404,
                        Message = "Post is not in favorites."
                    };
                }

                _dbContext.Favorites.Remove(favorite);
                await _dbContext.SaveChangesAsync();

                return new BaseResponseDto
                {
                    Code = 200,
                    Message = "Post removed from favorites."
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDto
                {
                    Code = 500,
                    Message = $"Failed to remove post from favorites: {ex.Message}"
                };
            }
        }

        public async Task<BaseResponseDto> ChangePostStatus(
            int postId,
            int userId,
            SalePostStatus status)
        {
            try
            {
                var post = await _dbContext.SalePosts
                    .FirstOrDefaultAsync(x => x.Id == postId && x.UserId == userId);

                if (post == null)
                {
                    return new BaseResponseDto
                    {
                        Code = 404,
                        Message = "Post not found."
                    };
                }

                post.Status = status;

                await _dbContext.SaveChangesAsync();

                return new BaseResponseDto
                {
                    Code = 200,
                    Message = $"Post status changed to {status}."
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDto
                {
                    Code = 500,
                    Message = $"Failed to change post status: {ex.Message}"
                };
            }
        }

        public async Task<BaseResponseDto> EditPost(EditSalePostRequest request)
        {
            try
            {
                var post = await _dbContext.SalePosts
                    .FirstOrDefaultAsync(x => x.Id == request.PostId && x.UserId == request.UserId);

                if (post == null)
                {
                    return new BaseResponseDto
                    {
                        Code = 404,
                        Message = "Post not found."
                    };
                }

                bool isRegionExists = await _dbContext.Regions
                    .AnyAsync(x => x.Id == request.RegionId);

                if (!isRegionExists)
                {
                    return new BaseResponseDto
                    {
                        Code = 400,
                        Message = "Invalid region."
                    };
                }

                bool isCategoryExists = await _dbContext.Categories
                    .AnyAsync(x => x.Id == request.CategoryId);

                if (!isCategoryExists)
                {
                    return new BaseResponseDto
                    {
                        Code = 400,
                        Message = "Invalid category."
                    };
                }
                post.RegionId = request.RegionId;
                post.CategoryId = request.CategoryId;
                post.Age = request.Age;
                post.Title = request.Title;
                post.Description = request.Description;
                post.Weight = request.Weight;
                post.Price = request.Price;
                post.Currency = request.Currency;

                await _dbContext.SaveChangesAsync();

                return new BaseResponseDto
                {
                    Code = 200,
                    Message = "Post updated successfully."
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDto
                {
                    Code = 500,
                    Message = $"Failed to update post: {ex.Message}"
                };
            }
        }


    }
}
