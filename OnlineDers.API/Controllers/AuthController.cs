using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OnlineDers.Common.Options;
using OnlineDers.Data.UnitOfWork;
using OnlineDers.DTOs.Auth;
using OnlineDers.Entities;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.RateLimiting;

namespace OnlineDers.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly JwtOptions _jwtOptions;

        public AuthController(IUnitOfWork uow, IOptions<JwtOptions> jwtOptions)
        {
            _uow = uow;
            _jwtOptions = jwtOptions.Value;
        }

        [HttpPost("register")]
        [EnableRateLimiting("AuthRegisterIp")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request, CancellationToken ct)
        {
            var existing = await _uow.Users.FindAsync(u => ((User)u).Email == request.Email, ct);
            if (existing is User)
            {
                return BadRequest(new { message = "Email already exists" });
            }

            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                IsActive = true
            };
            await _uow.Users.AddAsync(user, ct);

            // default role: Öğrenci
            var studentRole = (await _uow.Roles.FindAsync(r => ((Role)r).Name == "Öğrenci", ct)) as Role;
            if (studentRole != null)
            {
                await _uow.UserRoles.AddAsync(new UserRole { UserId = user.Id, RoleId = studentRole.Id }, ct);
            }

            await _uow.SaveChangesAsync(ct);
            return Ok(new { userId = user.Id });
        }

        [HttpPost("login")]
        [EnableRateLimiting("AuthLoginIp")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request, CancellationToken ct)
        {
            var user = await _uow.Users.FindAsync(u => ((User)u).Email == request.Email, ct) as User;
            if (user == null || !user.IsActive)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new ProblemDetails { Status = StatusCodes.Status403Forbidden, Title = "Forbidden", Detail = "User is inactive." });
            }
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return Unauthorized();
            }

            // roles
            var roles = (await _uow.UserRoles.GetAllAsync(ur => ((UserRole)ur).UserId == user.Id, ct))
                .Cast<UserRole>()
                .ToList();
            var roleNames = new List<string>();
            foreach (var ur in roles)
            {
                var role = await _uow.Roles.GetByIdAsync(ur.RoleId, ct) as Role;
                if (role != null) roleNames.Add(role.Name);
            }

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email)
            };
            foreach (var rn in roleNames)
            {
                claims.Add(new Claim(ClaimTypes.Role, rn));
            }

            var keyString = string.IsNullOrWhiteSpace(_jwtOptions.Key) ? (_jwtOptions.Secret ?? string.Empty) : _jwtOptions.Key;
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpiresMinutes);

            var token = new JwtSecurityToken(
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience,
                claims: claims,
                expires: expires,
                signingCredentials: creds);

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);
            return Ok(new
            {
                token = jwt,
                accessToken = jwt,
                expiresAt = expires,
                roles = roleNames
            });
        }
    }
}


