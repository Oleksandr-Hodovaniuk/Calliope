using System.ComponentModel.DataAnnotations;

namespace Authentication.Infrastructure.Email;

public class SmtpSettings
{
    [Required] public string Host { get; set; } = "";
    [Range(1, 65535)] public int Port { get; set; } = 587;
    public bool UseStartTls { get; set; } = true;
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    [Required, EmailAddress] public string FromAddress { get; set; } = "";
    public string FromName { get; set; } = "Calliope";
}
