namespace Authentication.Application.Users.Dtos;

public record RegisterResponseDto
(
    Guid Id,
    string Message = "To finish registration please confirm your email."
);
