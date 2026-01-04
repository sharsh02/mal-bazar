using malBazar.Interfaces;
using malBazarLib.Dtos;
using malBazarLib.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace malBazar.Services
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _config;
        private readonly DatabaseContext _dbContext;
        public AuthService(IConfiguration config, DatabaseContext dbContext)
        {
            _config = config;
            _dbContext = dbContext;
        }

        private async Task<string> CreateToken(string username,int userId)
        {
            var jwtSettings = _config.GetSection("Jwt");

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["Key"])
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim("userId", userId.ToString()),
                new Claim("role", "User")
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<BaseResponseDto<string>> CheckUser(AuthRequest request)
        {
            User user = _dbContext.Users.FirstOrDefault(x => x.Login == request.Login && !x.IsRemove);
            if (user == null)
            {
                return new BaseResponseDto<string>(404, "User not found", null);
            }
            if ( user.Password == request.Password)
            {
                string token = await CreateToken(user.Login, user.Id);
                return new BaseResponseDto<string>(200, "Authentication successful", token);
            }
            else
            {
                return new BaseResponseDto<string>(401, "Invalid password", null);

            }
        }

        public async Task<BaseResponseDto<string>> Register(AuthRequest request)
        {
            var existingUser = _dbContext.Users.FirstOrDefault(x => x.Login == request.Login);
            if (existingUser != null)
            {
                return new BaseResponseDto<string>(400, "Login already exists", null);
            }

            var newUser = new User
            {
                Login = request.Login,
                Password = request.Password 
            };

            _dbContext.Users.Add(newUser);
            await _dbContext.SaveChangesAsync();

            return new BaseResponseDto<string>(200, "Registration successful", newUser.Id.ToString());
        }
        public async Task<BaseResponseDto> DeleteUser(int userId)
        {
            var user = _dbContext.Users.FirstOrDefault(x => x.Id == userId);
            if (user == null)
            {
                return new BaseResponseDto(404, "User not found");
            }
            user.IsRemove = true;
            await _dbContext.SaveChangesAsync();
            return new BaseResponseDto(200, "User deleted successfully");
        }

    }
}
