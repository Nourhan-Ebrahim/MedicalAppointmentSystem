using Microsoft.AspNetCore.Mvc;
using Services.Abstraction.Contracts;
using Shared.Dtos.IdentityModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    public class AuthenticationController(IServiceManger _serviceManger):ApiController
    {
        [HttpPost("login")]
        public async Task<ActionResult<UserResultDto>> LoginAsync(LoginDto loginDto)
            => Ok(await _serviceManger.AuthenticationService.LoginAsync(loginDto));
        [HttpPost("register")]
        public async Task<ActionResult<UserResultDto>> RegiterAsync(RegisterDto registerDto)
            =>Ok(await _serviceManger.AuthenticationService.RegisterAsync(registerDto));

    }
}
