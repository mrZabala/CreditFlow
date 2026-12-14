using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using CreditFlow.BussinesLogic.Dtos.Auth;
using CreditFlow.BussinesLogic.Services.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CreditFlow.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService) { _authService = authService; }

        [HttpGet("roles")]
        [AllowAnonymous]
        public Task<IReadOnlyList<RoleResponseDto>> Roles(CancellationToken cancellationToken)
            => _authService.GetRolesAsync(cancellationToken);

        [HttpPost("register")]
        [AllowAnonymous]
        public Task<AuthResponseDto> Register(RegisterUserDto request, CancellationToken cancellationToken)
            => _authService.RegisterAsync(request, cancellationToken);

        [HttpPost("login")]
        [AllowAnonymous]
        public Task<AuthResponseDto> Login(LoginRequestDto request, CancellationToken cancellationToken) 
            => _authService.LoginAsync(request, cancellationToken);

        [HttpGet("me")]
        [Authorize]
        public Task<UserResponseDto> Me(CancellationToken cancellationToken)
        {
            var claim = User.FindFirst("UserId") ?? User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst(ClaimTypes.Name);
            if (claim == null || !int.TryParse(claim.Value, out var userId)) return Task.FromException<UserResponseDto>(new System.UnauthorizedAccessException("Token inválido."));
            return _authService.GetCurrentUserAsync(userId, cancellationToken);
        }
    }
}
