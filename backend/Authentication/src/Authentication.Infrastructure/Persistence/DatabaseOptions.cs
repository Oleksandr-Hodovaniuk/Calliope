using System.ComponentModel.DataAnnotations;

namespace Authentication.Infrastructure.Persistence;

internal class DatabaseOptions
{
    [Required]
    public string Host { get; init; } = default!;

    [Range(1, 65535)]
    public int Port { get; init; }

    [Required]
    public string Name { get; init; } = default!;

    [Required]
    public string User { get; init; } = default!;

    [Required]
    public string Password { get; init; } = default!;
}
