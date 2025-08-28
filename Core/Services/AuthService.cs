using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Services.Abstraction;
using Shared.AuthDto;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Options;
using Shared;

namespace Services
{
    public class AuthService(UserManager<AppUser> userManager,RoleManager<IdentityRole> roleManager,IOptions<JwtOptions> options) : IAuthService
    {
        public async Task<UserResultDto> LoginAsunc(LoginDto dto)
        {
            var user = await userManager.FindByEmailAsync(dto.Email);
            if (user is null) throw new UnauthorizedAccessException("Invalid Email or Password");
            var flag = await userManager.CheckPasswordAsync(user, dto.Password);
            if (!flag) throw new UnauthorizedAccessException("Invalid Email or Password");
            var roles = await userManager.GetRolesAsync(user);
            return new UserResultDto()
            {
                FullName = user.FullName,
                Email = user.Email,
                Token = await CreateJwtToken(user),
                Role = roles.FirstOrDefault()
            };
        }

        public async Task<UserResultDto> RegisterAsync(RegisterDto dto)
        {
            var user = new AppUser()
            {
                FullName = dto.FullName,
                UserName = dto.UserName,
                Email = dto.Email,
            };
            var result = await userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded) throw new Exception("Something went wrong");
            if (!await roleManager.RoleExistsAsync(dto.Role))
            {
                await roleManager.CreateAsync(new IdentityRole()
                {
                    Name = dto.Role
                });

            }
            await userManager.AddToRoleAsync(user, dto.Role);
            var roles = await userManager.GetRolesAsync(user);
            return new UserResultDto()
            {
                FullName = user.FullName,
                Email = user.Email,
                Token = await  CreateJwtToken(user),
                Role = roles.FirstOrDefault()
            };
        }
        private async Task<string> CreateJwtToken(AppUser user)
        {
            var jwtSettings = options.Value;
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Email, user.Email)

            };
            var roles = await userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            var SecurityKey= new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey));
            
                var token = new JwtSecurityToken(
                   issuer: jwtSettings.Issuer,
                    audience: jwtSettings.Audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddDays(jwtSettings.DurationInDays),
                    signingCredentials: new SigningCredentials(SecurityKey, SecurityAlgorithms.HmacSha256Signature)

                    );
                return new JwtSecurityTokenHandler().WriteToken(token);
            
        }
    }
}
