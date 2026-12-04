using Authentication.Application.Common.Interfaces;
using Authentication.Application.Users.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Application.Users.Commands.Queries;

public record GetUsersQuery : IRequest<ICollection<UserResponseDto>>;

internal class GetUsersHandler(IApplicationDbContext _context) : IRequestHandler<GetUsersQuery, ICollection<UserResponseDto>>
{
    public async Task<ICollection<UserResponseDto>> Handle(GetUsersQuery request, CancellationToken ct)
    {
        return await _context.Users
            .AsNoTracking()
            .Select( u => new UserResponseDto
            (
                u.Id,
                u.Email,
                u.Role.Name,
                u.EmailConfirmed,
                u.IsActive,
                u.CreatedAt,
                u.UpdatedAt
            ))
            .ToListAsync(ct);
    }
}
