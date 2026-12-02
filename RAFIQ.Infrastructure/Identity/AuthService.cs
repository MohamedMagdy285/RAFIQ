using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RAFIQ.Application.auth;
using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Identity
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ITokenService _jwtTokenService;

        public AuthService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager ,ITokenService jwtTokenService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtTokenService = jwtTokenService;
        }
        public async Task<ServiceResult<UserResponse>> RegisterAsync(RegisterDTO model)
        {

            var isExistEmail = await CheckEmailExists(model.Email);

            if(isExistEmail)
                return new ServiceResult<UserResponse>() { Succeeded = false, Message = "User already exists" };

            var isExistingPhoneNumber = await CheckPhoneNumberExists(model.PhoneNumber);

            if (isExistingPhoneNumber)
                return new ServiceResult<UserResponse>() { Succeeded = false, Message = "PhoneNumber already exists" };

            var newUser = new AppUser()
            {
                UserName = model.UserName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber
            };

            var result = await _userManager.CreateAsync(newUser, model.Password);

            if(!result.Succeeded)
                return new ServiceResult<UserResponse>() { Succeeded = false, Message = "User creation failed" };

            var roleResult = await _userManager.AddToRoleAsync(newUser, "Student");

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(newUser);
                return new ServiceResult<UserResponse>() { Succeeded = false, Message = "User creation failed" };
            }


            var userModel = new UserModel()
            {
                UserId = newUser.Id,
                UserName = newUser.UserName,
                Email = newUser.Email,
                PhoneNumber = newUser.PhoneNumber
            };


            var userResponse = new UserResponse()
            {
                UserName = newUser.UserName,
                Email = newUser.Email,
                PhoneNumber = newUser.PhoneNumber,
                Token = await _jwtTokenService.CreateTokenAsync(userModel)
            };

            return new ServiceResult<UserResponse>() { Succeeded = true, Message = "User created successfully", Data = userResponse};
        }

        public async Task<ServiceResult<UserResponse>> LoginAsync(LoginDTO model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);

            if(user is null)
                return new ServiceResult<UserResponse>() { Succeeded = false, Message = "Email or Password Invalid" };

            var signInResult = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);

            if(!signInResult.Succeeded)
                return new ServiceResult<UserResponse>() { Succeeded = false, Message = "Email or Password Invalid" };

            var userModel = new UserModel()
            {
                UserId = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber
            };

            var userResponse = new UserResponse()
            {
                UserName = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Token = await _jwtTokenService.CreateTokenAsync(userModel)
            };

            return new ServiceResult<UserResponse>() { Succeeded = true, Message = "Login successfully", Data = userResponse };


        }

        public async Task<bool> CheckEmailExists(string email)
        {
            var isExist = await _userManager.Users.AnyAsync(user => user.Email == email);
            return isExist;
        }

        public async Task<bool> CheckPhoneNumberExists(string phoneNumber)
        {
            var isExist = await _userManager.Users.AnyAsync(user => user.PhoneNumber == phoneNumber);
            return isExist;
        }

        //public async Task<AuthResult> LogoutAsync()
        //{
        //    await _signInManager.SignOutAsync();
        //    return new AuthResult() { Succeeded = true, Message = "Logout successfully" };
        //}
    }
}
