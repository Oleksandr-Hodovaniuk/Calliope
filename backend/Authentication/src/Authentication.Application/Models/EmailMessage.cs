namespace Authentication.Application.Models;

public record EmailMessage
(
    string To,
    string Subject,
    string Body,
    bool IsHtml = true
);
