using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ToDo.Core.DTOs;
using ToDo.Core.Interfaces;

namespace ToDo.Api.Controllers
{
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
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                await _authService.RegisterAsync(dto);
                return Ok(new { message = "Пользователь успешно зарегистрирован" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var response = await _authService.LoginAsync(dto);
                
                // Записываем Refresh Token в безопасные куки HttpOnly
                SetRefreshTokenCookie(response.RefreshToken);
                
                // Возвращаем только Access Token и Email в теле ответа (XSS-защита)
                return Ok(new { Token = response.Token, Email = response.Email });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequestDto request)
        {
            var refreshToken = Request.Cookies["refreshToken"];
            
            if (string.IsNullOrEmpty(refreshToken))
            {
                return Unauthorized(new { message = "Refresh Token отсутствует в куках." });
            }

            try
            {
                var dto = new TokenRequestDto(request.Token, refreshToken);
                var response = await _authService.RefreshAsync(dto);
                
                // Перезаписываем обновленный Refresh Token (ротация)
                SetRefreshTokenCookie(response.RefreshToken);
                
                return Ok(new { Token = response.Token, Email = response.Email });
            }
            catch (Exception ex)
            {
                // При любой ошибке авторизации сбрасываем недействительную куку
                Response.Cookies.Delete("refreshToken", new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Path = "/"
                });
                return Unauthorized(new { message = ex.Message });
            }
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            
            if (!string.IsNullOrEmpty(refreshToken))
            {
                try
                {
                    await _authService.RevokeAsync(refreshToken);
                }
                catch
                {
                    // Игнорируем ошибки для надежности процесса выхода
                }
            }

            // Очищаем куку на клиенте
            Response.Cookies.Delete("refreshToken", new CookieOptions 
            { 
                HttpOnly = true, 
                Secure = true, 
                SameSite = SameSiteMode.Strict,
                Path = "/" 
            });

            return Ok(new { message = "Вы успешно вышли из системы." });
        }

        private void SetRefreshTokenCookie(string refreshToken)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true, // Передача только по шифрованному каналу (HTTPS)
                SameSite = SameSiteMode.Strict, // Защита от CSRF
                Expires = DateTime.UtcNow.AddDays(7), // Совпадает со временем жизни токена в БД
                Path = "/"
            };
            Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
        }
    }

    public record RefreshRequestDto(string Token);
}