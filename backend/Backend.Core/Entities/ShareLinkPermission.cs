namespace Backend.Core.Entities;

public class ShareLinkPermission
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public long ShareLinkId { get; set; }
    public SharePermissionType PermissionType { get; set; }
}