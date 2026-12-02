using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RAFIQ.APIs.Errors;
using RAFIQ.Application.auth;
using RAFIQ.Application.DTOs.Auth;

namespace RAFIQ.APIs.Controllers
{
    public class AccountController : ApisControllerBase
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserResponse>> Register(RegisterDTO model)
        {
            var result = await _authService.RegisterAsync(model);

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Message));

            return Ok(result.Data);
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserResponse>> Login(LoginDTO model)
        {
            var result = await _authService.LoginAsync(model);

            if(!result.Succeeded)
                return Unauthorized(new ApiResponse(401, result.Message));

            return Ok(result.Data);
        }

        [HttpGet("email-exists")]
        public async Task<ActionResult<bool>> EmailExists(string email)
        {
            var isExist = await _authService.CheckEmailExists(email);

            return isExist;
        }

        [HttpGet("phoneNumber-exists")]
        public async Task<ActionResult<bool>> PhoneNumberExists(string phoneNumber)
        {
            var isExist = await _authService.CheckPhoneNumberExists(phoneNumber);

            return isExist;
        }

        //[HttpPost("logout")]
        //public async Task<ActionResult> Logout()
        //{
        //    var result = await _authService.LogoutAsync();
        //    if(!result.Succeeded)
        //        return BadRequest(result.Message);
        //    return Ok();
        //}
    }
}
