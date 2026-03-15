using Backend.Common.Enums;

namespace Backend.Contracts.Api.Requests;

public record CreateShareLinkRequest
{
    public Guid OwnerId { get; init; }
    public List<SharePermissionType> Permissions { get; init; } = [];
}
