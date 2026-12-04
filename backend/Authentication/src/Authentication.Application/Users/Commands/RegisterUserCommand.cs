using Authentication.Application.Exceptions;
using Authentication.Application.Interfaces;
using Authentication.Application.Models;
using Authentication.Application.Users.Dtos;
using Authentication.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Authentication.Application.Users.Commands;

public record RegisterUserCommand(CreateUserDto Dto) : IRequest<RegisterResponseDto>;

internal class RegisterUserHadnler(IApplicationDbContext _context, IPasswordHasher<User> _passwordHasher, ITokenGenerator _tokenGenerator)
    : IRequestHandler<RegisterUserCommand, RegisterResponseDto>
{
    public async Task<RegisterResponseDto> Handle(RegisterUserCommand request, CancellationToken ct = default)
    {
        var normalizedEmail = request.Dto.Email.Trim().ToUpperInvariant();

        var emailExists = await _context.Users
            .AnyAsync(u => u.NormalizedEmail == normalizedEmail, ct);

        if (emailExists)
        {
            throw new EmailAlreadyExistsException(request.Dto.Email);
        }
            
        var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "User", ct)
            ?? throw new InvalidOperationException("Default role not found.");
        
        var user = new User
        {
            Id = Guid.CreateVersion7(),
            Email = request.Dto.Email.Trim(),
            NormalizedEmail = request.Dto.Email.Trim().ToUpperInvariant(),
            Role = role,
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, request.Dto.Password);

        var emailToken = _tokenGenerator.Generate();

        var emailConfirmationToken = new EmailConfirmationToken
        {
            TokenHash = _tokenGenerator.Hash(emailToken),
            ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(30)    
        };

        user.EmailConfirmationTokens.Add(emailConfirmationToken);

        var email = new EmailMessage(
           request.Dto.Email,
           "Email confirmation",
           $"""
            <b>Hello! Here is your email confirmation token:</b>
            <h1 style="font-size: 28px; font-weight: bold;">
                {emailToken}
            </h1>
            """);

        _context.Users.Add(user);
        _context.OutboxMessages.Add(new OutboxMessage
        {
            Id = Guid.CreateVersion7(),
            Type = nameof(EmailMessage),
            Content = JsonSerializer.Serialize(email),
            CreatedAt = DateTimeOffset.UtcNow
        });

        await _context.SaveChangesAsync(ct);

        return new RegisterResponseDto(user.Id);
    } 
}