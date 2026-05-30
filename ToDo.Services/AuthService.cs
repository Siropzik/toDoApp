using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ToDo.Core.DTOs;
using ToDo.Core.Entities;
using ToDo.Core.Interfaces;
using ToDo.Data;

namespace ToDo.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public async Task RegisterAsync(RegisterDto dto)
    {
        var emailLower = dto.Email.ToLower();

        if (await _context.Users.AnyAsync(u => u.Email == emailLower))
        {
            throw new Exception("Пользователь с таким email уже существует.");
        }

        string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        var user = new User
        {
            Email = emailLower,
            PasswordHash = passwordHash
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var emailLower = dto.Email.ToLower();

        var user = await _context.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Email == emailLower);

        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Неверный email или пароль.");
        }

        var accessToken = GenerateJwtToken(user);
        var refreshToken = CreateRefreshToken(user.Id);

        user.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync();

        return new AuthResponseDto(accessToken, refreshToken.Token, user.Email);
    }

    public async Task<AuthResponseDto> RefreshAsync(TokenRequestDto dto)
    {
        var principal = GetPrincipalFromExpiredToken(dto.Token);
        
        var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
        {
            throw new SecurityTokenException("Некорректный Access Token: отсутствует идентификатор пользователя.");
        }

        var user = await _context.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            throw new SecurityTokenException("Пользователь не найден.");
        }

        var storedRefreshToken = user.RefreshTokens.FirstOrDefault(t => t.Token == dto.RefreshToken);

        if (storedRefreshToken == null)
        {
            throw new SecurityTokenException("Refresh Token не найден.");
        }

        // --- Breach Detection (Защита от компрометации сессии) ---
        if (!storedRefreshToken.IsActive)
        {
            // Если токен неактивен, но был отозван ранее или заменен другим токеном,
            // значит, это попытка повторного использования использованного токена (компрометация).
            if (storedRefreshToken.RevokedAt != null || storedRefreshToken.ReplacedByToken != null)
            {
                // Принудительно отзываем все активные сессии пользователя
                foreach (var token in user.RefreshTokens.Where(t => t.IsActive))
                {
                    token.RevokedAt = DateTime.UtcNow;
                }
                
                await _context.SaveChangesAsync();
                throw new SecurityTokenException("Попытка повторного использования токена! Все активные сессии были сброшены в целях безопасности.");
            }

            throw new SecurityTokenException("Срок действия Refresh Token истек.");
        }

        // Token Rotation (Ротация): генерируем новую пару токенов
        var newAccessToken = GenerateJwtToken(user);
        var newRefreshToken = CreateRefreshToken(user.Id);

        // Помечаем старый токен как замененный новым
        storedRefreshToken.RevokedAt = DateTime.UtcNow;
        storedRefreshToken.ReplacedByToken = newRefreshToken.Token;

        user.RefreshTokens.Add(newRefreshToken);
        await _context.SaveChangesAsync();

        return new AuthResponseDto(newAccessToken, newRefreshToken.Token, user.Email);
    }

    public async Task RevokeAsync(string refreshToken)
    {
        var token = await _context.RefreshTokens.FirstOrDefaultAsync(t => t.Token == refreshToken);
        if (token == null)
        {
            throw new Exception("Refresh Token не найден.");
        }

        if (token.IsActive)
        {
            token.RevokedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email)
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15), // Устанавливаем время жизни JWT 15 минут
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private RefreshToken CreateRefreshToken(int userId)
    {
        return new RefreshToken
        {
            Token = GenerateRandomToken(),
            ExpiresAt = DateTime.UtcNow.AddDays(7), // Refresh Token живет 7 дней
            UserId = userId
        };
    }

    private string GenerateRandomToken()
    {
        var randomNumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
    {
        var jwtSettings = _config.GetSection("Jwt");
        var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwtSettings["Audience"],
            ValidateLifetime = false, // Игнорируем время жизни истекшего токена
            ClockSkew = TimeSpan.Zero
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

        if (securityToken is not JwtSecurityToken jwtSecurityToken ||
            !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
        {
            throw new SecurityTokenException("Некорректный Access Token.");
        }

        return principal;
    }
}