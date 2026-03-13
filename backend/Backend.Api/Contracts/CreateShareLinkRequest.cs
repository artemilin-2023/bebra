using Backend.Core.Entities;

namespace Backend.Api.Contracts;

public class CreateShareLinkRequest
{
    public Guid OwnerUserId { get; set; }
    public List<SharePermissionType> Permissions { get; set; } = [];
}
