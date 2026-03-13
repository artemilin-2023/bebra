namespace Backend.Core.Entities;

public class ShareLink
{
    public long Id { get; set; }
    public Guid OwnerUserId { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
