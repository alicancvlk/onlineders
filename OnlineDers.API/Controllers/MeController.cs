using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineDers.Business.Interfaces;
using OnlineDers.DTOs.Users;
using System.IdentityModel.Tokens.Jwt;

namespace OnlineDers.API.Controllers
{
    [ApiController]
    [Route("api/me")]
    [Authorize]
    [Produces("application/json")]
    public class MeController : ControllerBase
    {
        private readonly IUserSelfService _service;

        public MeController(IUserSelfService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<UserDetailDto>> Get(CancellationToken ct = default)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            var dto = await _service.GetMeAsync(currentUserId, ct);
            return Ok(dto);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UserSelfUpdateDto dto, CancellationToken ct = default)
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
            var currentUserId = Guid.Parse(sub);
            await _service.UpdateMeAsync(currentUserId, dto, ct);
            return NoContent();
        }
    }
}


