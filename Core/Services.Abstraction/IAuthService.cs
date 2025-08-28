using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.AuthDto;

namespace Services.Abstraction
{
      public interface IAuthService
    {
        Task<UserResultDto> LoginAsunc(LoginDto dto);
        Task<UserResultDto> RegisterAsync(RegisterDto dto);
    }
}
