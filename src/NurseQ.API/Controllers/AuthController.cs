using Microsoft.AspNetCore.Mvc;
using NurseQ.API.DTOs;
using NurseQ.Domain.Interfaces;

namespace NurseQ.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly INurseRepository _nurseRepo;

    public AuthController(INurseRepository nurseRepo)
    {
        _nurseRepo = nurseRepo;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var nurse = await _nurseRepo.GetByUsernameAsync(request.Username);
        if (nurse == null || !BCrypt.Net.BCrypt.Verify(request.Password, nurse.PasswordHash))
        {
            return Unauthorized(new { message = "Identifiants invalides" });
        }

        return Ok(new LoginResponse(nurse.Id, nurse.FullName, nurse.Username));
    }

    [HttpGet("nurses")]
    public async Task<ActionResult<IEnumerable<object>>> GetNurses()
    {
        var nurses = await _nurseRepo.GetAllActiveAsync();
        return Ok(nurses.Select(n => new { n.Id, n.FullName, n.Username }));
    }
}
