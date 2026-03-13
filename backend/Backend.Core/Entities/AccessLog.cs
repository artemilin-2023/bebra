namespace Backend.Core.Entities;

public class AccessLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public long ShareLinkId { get; set; }
    public string Action { get; set; } = string.Empty;
    public bool Success { get; set; }
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
}
