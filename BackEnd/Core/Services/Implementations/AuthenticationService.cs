using Domain.Entities.IdentityModule;
using Domain.Exceptions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Services.Abstraction.Contracts;
using Shared.Common;
using Shared.Dtos.IdentityModule;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementations
{
    public class AuthenticationService(UserManager<User> _userManager,IOptions<JwtOptions> _options) : IAuthenticationService
    {
        public async Task<UserResultDto> LoginAsync(LoginDto loginDto)
        {
            //check If Email Exist
         var user=await   _userManager.FindByEmailAsync(loginDto.Email);
            if (user is null) throw new UnAuthorizedException();
            //check Password
            var result= await _userManager.CheckPasswordAsync(user, loginDto.Password);
            if (!result) throw new UnAuthorizedException();
            return new UserResultDto(user.Id, user.FullName, user.Email, user.UserType.ToString(), await CreateTokenAsync(user));


        }

        public async Task<UserResultDto> RegisterAsync(RegisterDto registerDto)
        {
            var user = new User()
            {
                FullName = registerDto.FullName,
                Email = registerDto.Email,
                PhoneNumber = registerDto.PhoneNumber,
                UserType = UserType.Patient ,// Default,
                UserName=registerDto.Email,


            };
            var result= await _userManager.CreateAsync(user,registerDto.Password);
            if (!result.Succeeded)
            {
                var errors=result.Errors.Select(e=>e.Description).ToList();
                throw new ValidationException(errors);
            }
            await _userManager.AddToRoleAsync(user, "Patient");
            return new UserResultDto(user.Id, user.FullName, user.Email,user.UserType.ToString(),await CreateTokenAsync(user));
          
        }

        private async Task<string> CreateTokenAsync(User user)
        {
            var jwtOptions=_options.Value;
            //claims 
            var claims = new List<Claim>()
           {
                        new Claim(ClaimTypes.NameIdentifier, user.Id),  

               new Claim(ClaimTypes.Name,user.FullName),
               new Claim(ClaimTypes.Email,user.Email),
           };
            //roles
            var roles=await _userManager.GetRolesAsync(user);
            foreach(var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role,role));

            }
            //secret Key
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey));
            var signingCredentials = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(issuer:jwtOptions.Issuer,audience:jwtOptions.Audience,claims:claims,
                expires:DateTime.UtcNow.AddDays(jwtOptions.ExpirationInDays),signingCredentials:signingCredentials);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
