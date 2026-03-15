using Backend.Core.Abstractions;

namespace Backend.Core.Entities;

public class ShareLink :
    EntityBase<long>
{
    public Guid OwnerId { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime CreatedAt { get; set; }

    public User Owner { get; set; } = null!;
}
