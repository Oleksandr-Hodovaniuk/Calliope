namespace Authentication.Application.Users.Dtos;

public record UserResponseDto
(
    Guid Id,
    string Email,
    string Role,
    bool EmailConfirmed,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt
);
