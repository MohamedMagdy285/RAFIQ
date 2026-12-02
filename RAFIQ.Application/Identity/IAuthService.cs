using RAFIQ.Application.DTOs;
using RAFIQ.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.auth
{
    public interface IAuthService
    {
        Task<ServiceResult<UserResponse>> RegisterAsync(RegisterDTO model);
        Task<ServiceResult<UserResponse>> LoginAsync(LoginDTO model);
        Task<bool> CheckEmailExists(string email);
        Task<bool> CheckPhoneNumberExists(string phoneNumber);
        //Task<ServiceResult<UserResponse>> LogoutAsync();
    }
}
