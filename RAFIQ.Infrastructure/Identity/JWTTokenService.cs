using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RAFIQ.Application.auth;
using RAFIQ.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Identity
{
    public class JWTTokenService : ITokenService
    {
        private readonly UserManager<AppUser> _userMnager;
        private readonly IConfiguration _configuration;

        public JWTTokenService(UserManager<AppUser> userMnager, IConfiguration configuration)
        {
            _userMnager = userMnager;
            _configuration = configuration;
        }
        public async Task<string> CreateTokenAsync(UserModel user)
        {
            //Private Claims
            var privateClaims = new List<Claim>()
            {
               new Claim(ClaimTypes.NameIdentifier, user.UserId),
               new Claim(ClaimTypes.Name, user.UserName),
               new Claim(ClaimTypes.Email, user.Email),
               new Claim(ClaimTypes.MobilePhone, user.PhoneNumber),
            };

            var appUser = await _userMnager.FindByEmailAsync(user.Email);

            var roles = await _userMnager.GetRolesAsync(appUser);

            foreach (var role in roles)
            {
                privateClaims.Add(new Claim(ClaimTypes.Role, role));
            }

            // Key
            var authKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]));


            var token = new JwtSecurityToken(
                // RegisterdClaims
                issuer: _configuration["JWT:ValidIssuer"],
                audience: _configuration["JWT:ValidAudience"],
                expires: DateTime.Now.AddDays(double.Parse(_configuration["JWT:DurationInDays"])),
                // Private Claims
                claims: privateClaims,
                //Key & Header(Security Algorithm)
                signingCredentials: new SigningCredentials(authKey, SecurityAlgorithms.HmacSha256Signature)
                );

            // Generate Token
            return new JwtSecurityTokenHandler().WriteToken(token);


        }
    }
}
