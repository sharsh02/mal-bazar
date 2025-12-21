using malBazar.Interfaces;
using malBazar.Services;
using malBazarLib.Entities;
using malBazarLib.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using System.Text;

namespace malBazar.Configuration
{
    public class ConfigurationServices
    {
        public static void Configure(IServiceCollection services, IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection("Jwt");
            var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]);

            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidIssuer = jwtSettings["Issuer"],
                        ValidAudience = jwtSettings["Audience"],
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(key)
                    };
                });

            services.AddAuthorization();

            var dataSourceBuilder = new NpgsqlDataSourceBuilder(configuration.GetConnectionString("Default"));
            dataSourceBuilder.EnableDynamicJson();
            var dbDataSource = dataSourceBuilder.Build();

            services.AddSingleton<HttpHelper>();
            services.AddDbContext<DatabaseContext>(options =>
            {
                options.UseNpgsql(dbDataSource);
            });

            services.AddScoped<IInfomationService, InfomationService>();
            services.AddScoped<IPostManageService, PostManageService>();
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<IAuthService, AuthService>();
        }
    }
}
