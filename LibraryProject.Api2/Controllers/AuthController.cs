using LibraryProject.Core.IServices;
using LibraryProject.Core.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        try
        {
            await _authService.RegisterAsync(request);
            return Ok("המשתמש נרשם בהצלחה");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        try
        {
            var token = await _authService.LoginAsync(request);

       
            Response.Cookies.Append("token", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true, 
                SameSite = SameSiteMode.None, 
                Expires = DateTimeOffset.Now.AddHours(12),
                Path = "/"
            });
            // פורסים את הטוקן לקבלת המידע
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            // מדפיסים את כל ה-Claims לדיבאג
            foreach (var claim in jwt.Claims)
                Console.WriteLine($"Claim: {claim.Type} = {claim.Value}");

            var username = jwt.Claims.FirstOrDefault(c => c.Type == "unique_name")?.Value
                        ?? jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value
                        ?? jwt.Claims.FirstOrDefault(c => c.Type == "name")?.Value;

            var role = jwt.Claims.FirstOrDefault(c => c.Type == "role")?.Value
                    ?? jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

            var userId = jwt.Claims.FirstOrDefault(c => c.Type == "nameid")?.Value
                      ?? jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            var memberId = jwt.Claims.FirstOrDefault(c => c.Type == "memberId")?.Value;
            return Ok(new { username, role, userId, memberId });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Append("token", "", new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Expires = DateTimeOffset.Now.AddDays(-1),
            Path = "/"
        });
        return Ok(new { message = "התנתקת בהצלחה" });
    }

   
    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var memberId = User.FindFirst("memberId")?.Value; // ✅ חדש
        return Ok(new { username, role, userId, memberId });
    }
}