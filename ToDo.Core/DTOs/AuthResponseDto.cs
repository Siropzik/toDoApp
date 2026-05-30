namespace ToDo.Core.DTOs;

public record AuthResponseDto(string Token, string RefreshToken, string Email);