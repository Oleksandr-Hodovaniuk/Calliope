namespace Authentication.Domain.Entities;

public class OutboxMessage : BaseEntity
{
    public string Type { get; set; } = default!;
    public string Content { get; set; } = default!;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? ProcessedAt { get; set; }
    public int RetryCount { get; set; }
}
