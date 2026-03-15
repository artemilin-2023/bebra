using Backend.Common.Enums;
using Backend.Core.Entities;

namespace Backend.Application.Services;

public static class PermissionEvaluator
{
    public static bool HasPermission(
        IEnumerable<ShareLinkPermission> permissions,
        SharePermissionType needed)
        => permissions.Any(p => p.PermissionType == needed);
}