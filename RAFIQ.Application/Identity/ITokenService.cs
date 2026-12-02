using RAFIQ.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.auth
{
    public interface ITokenService
    {
        Task<string> CreateTokenAsync(UserModel user);
    }
}
