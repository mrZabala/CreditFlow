using AutoMapper;
using CreditFlow.BussinesLogic.Dtos.Auth;
using CreditFlow.BussinesLogic.Helpers;
using CreditFlow.BussinesLogic.Services.Abstract;
using CreditFlow.Common.Constants;
using CreditFlow.Common.Exceptions;
using CreditFlow.Common.Helpers;
using CreditFlow.DataAccess.Repositories.Abstract;
using CreditFlow.Domain.Entities.Auth;
using System.Collections.Generic;
using System.Linq;
namespace CreditFlow.BussinesLogic.Services.Concrete
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _users;
        private readonly IRoleRepository _roles;
        private readonly IMapper _mapper;
        private readonly JwtTokenGenerator _tokens;
        public AuthService(
            IUserRepository users,
            IRoleRepository roles,
            IMapper mapper,
            JwtTokenGenerator tokens
        )
        {
            _users = users;
            _roles = roles;
            _mapper = mapper;
            _tokens = tokens;
        }
        public async Task<IReadOnlyList<RoleResponseDto>> GetRolesAsync(CancellationToken cancellationToken = default)
        {
            var roles = await _roles.GetAllAsync(cancellationToken);
            return roles.Select(role => new RoleResponseDto
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description
            }).ToList();
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterUserDto request, CancellationToken cancellationToken = default)
        {
            if (await _users.ExistsByEmailOrUsernameAsync(request.Email, request.Username, cancellationToken))
                throw ErrorCatalog.Create(ErrorCodes.EmailOrUsernameAlreadyRegistered);

            var role = await _roles.GetByIdAsync(request.RoleId, cancellationToken);

            if (role == null)
                throw ErrorCatalog.Create(ErrorCodes.RoleNotFound);

            var user = _mapper.Map<User>(request);
            user.PasswordHash = PasswordHasher.Hash(request.Password);
            user.Role = role; user.Active = true;

            await _users.AddAsync(user, cancellationToken);
            await _users.SaveChangesAsync(cancellationToken);

            return new AuthResponseDto
            {
                Token = _tokens.Generate(user),
                User = _mapper.Map<UserResponseDto>(user)
            };
        }
        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
        {
            var user = await _users.GetByUsernameOrEmailAsync(request.UsernameOrEmail, cancellationToken);
            if (user == null || !PasswordHasher.Verify(request.Password, user.PasswordHash))
                throw ErrorCatalog.Create(ErrorCodes.InvalidCredentials);
            if (!user.Active || user.IsDeleted)
                throw ErrorCatalog.Create(ErrorCodes.UserInactiveOrBlocked);
            user.LastLoginDate = System.DateTime.UtcNow;
            await _users.SaveChangesAsync(cancellationToken);

            return new AuthResponseDto { Token = _tokens.Generate(user), User = _mapper.Map<UserResponseDto>(user) };
        }

        public async Task<UserResponseDto> GetCurrentUserAsync(int userId, CancellationToken cancellationToken = default)
        {
            var user = await _users.GetByIdAsync(userId, cancellationToken);
            if (user == null || !user.Active)
                throw ErrorCatalog.Create(ErrorCodes.UserInactiveOrBlocked);
            return _mapper.Map<UserResponseDto>(user);
        }
    }
}
