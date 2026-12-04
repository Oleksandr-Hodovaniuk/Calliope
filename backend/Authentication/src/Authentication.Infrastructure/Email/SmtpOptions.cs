using System.ComponentModel.DataAnnotations;

namespace Authentication.Infrastructure.Email;

public class SmtpOptions
{
    [Required] public string Host { get; set; } = default!;
    [Range(1, 65535)] public int Port { get; set; } = 587;
    public bool UseStartTls { get; set; } = true;
    [Required]
    public string Username { get; set; } = default!;
    [Required]
    public string Password { get; set; } = default!;
    [Required, EmailAddress] public string FromAddress { get; set; } = default!;
    public string FromName { get; set; } = default!;
}