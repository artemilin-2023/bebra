using Backend.Api.Contracts;
using Backend.Core.Entities;
using Backend.Core.Services;
using Backend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Api.Controllers;

[ApiController]
[Route("api/share-links")]
public class ShareLinksController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly SqidsSlugService _slugService;

    public ShareLinksController(AppDbContext db, SqidsSlugService slugService)
    {
        _db = db;
        _slugService = slugService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateShareLinkRequest request)
    {
        var link = new ShareLink
        {
            OwnerUserId = request.OwnerUserId,
        };

        _db.ShareLinks.Add(link);
        _db.ShareLinkPermissions.AddRange(
            request.Permissions.Select(p => new ShareLinkPermission
            {
                ShareLinkId = link.Id,
                PermissionType = p
            }));

        await _db.SaveChangesAsync();

        return Ok(new { slug = _slugService.Encode(link.Id) });
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var linkId = _slugService.Decode(slug);
        if (linkId is null) return NotFound();
        var link = await _db.ShareLinks.FirstOrDefaultAsync(x => x.Id == linkId);
        if (link is null) return NotFound();

        var permissions = await _db.ShareLinkPermissions
            .Where(x => x.ShareLinkId == link.Id)
            .Select(x => x.PermissionType)
            .ToListAsync();

        return Ok(new
        {
            slug,
            link.IsRevoked,
            permissions
        });
    }

    [HttpPost("{slug}/revoke")]
    public async Task<IActionResult> Revoke(string slug)
    {
        var linkId = _slugService.Decode(slug);
        if (linkId is null) return NotFound();
        var link = await _db.ShareLinks.FirstOrDefaultAsync(x => x.Id == linkId);
        if (link is null) return NotFound();

        link.IsRevoked = true;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("{slug}/commands/pause-resume")]
    public async Task<IActionResult> PauseResume(string slug)
        => await ExecuteCommand(slug, SharePermissionType.PauseResume, "pause-resume");

    [HttpPost("{slug}/commands/next-track")]
    public async Task<IActionResult> NextTrack(string slug)
        => await ExecuteCommand(slug, SharePermissionType.NextTrack, "next-track");

    private async Task<IActionResult> ExecuteCommand(string slug, SharePermissionType needed, string action)
    {
        var linkId = _slugService.Decode(slug);
        if (linkId is null) return NotFound();
        var link = await _db.ShareLinks.FirstOrDefaultAsync(x => x.Id == linkId);
        if (link is null) return NotFound();
        if (link.IsRevoked) return BadRequest("Link revoked");

        var permissions = await _db.ShareLinkPermissions
            .Where(x => x.ShareLinkId == link.Id)
            .ToListAsync();

        var allowed = PermissionEvaluator.HasPermission(permissions, needed);

        _db.AccessLogs.Add(new AccessLog
        {
            ShareLinkId = link.Id,
            Action = action,
            Success = allowed
        });

        await _db.SaveChangesAsync();

        if (!allowed) return Forbid();
        return Ok(new { ok = true, mocked = true });
    }
}
