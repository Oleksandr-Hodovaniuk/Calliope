namespace Authentication.Application.Users.Dtos;

public record AuthResponseDto
(
    string AccessToken,
    string Refreshtoken
);
