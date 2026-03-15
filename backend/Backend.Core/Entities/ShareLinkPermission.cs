using Backend.Common.Enums;
using Backend.Core.Abstractions;

namespace Backend.Core.Entities;

public class ShareLinkPermission : 
    EntityBase<Guid>
{
    public long ShareLinkId { get; set; }
    public SharePermissionType PermissionType { get; set; }

    public ShareLink ShareLink { get; set; } = null!;
}