using Backend.Core.Abstractions;

namespace Backend.Core.Entities;

public class AccessLog :
    EntityBase<Guid>
{
    public long ShareLinkId { get; set; }
    public string Action { get; set; } = string.Empty;
    public bool Success { get; set; }
    public DateTime Timestamp { get; set; }

    public ShareLink ShareLink { get; set; } = null!;
}
