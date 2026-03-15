//using Backend.Contracts.Api.Requests;
//using Backend.Core.Entities;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.ModelBinding;
//using Microsoft.EntityFrameworkCore;

//namespace Backend.Api.Controllers;

//[ApiController]
//[Route("api/links/share")]
//public class ShareLinksController : ControllerBase
//{
//    private readonly AppDbContext _db;
//    private readonly SqidsSlugService _slugService;

//    public ShareLinksController(AppDbContext db, SqidsSlugService slugService)
//    {
//        _db = db;
//        _slugService = slugService;
//    }

//    [HttpPost]
//    public async Task<IActionResult> Create([FromBody] CreateShareLinkRequest request)
//    {
//        var link = new ShareLink
//        {
//            OwnerId = request.OwnerId,
//        };

//        _db.ShareLinks.Add(link);
//        _db.ShareLinkPermissions.AddRange(
//            request.Permissions.Select(p => new ShareLinkPermission
//            {
//                ShareLinkId = link.Id,
//                PermissionType = p
//            }));

//        await _db.SaveChangesAsync();

//        return Ok(new { slug = _slugService.Encode(link.Id) });
//    }

//    [HttpGet("{slug:string}")]
//    public async Task<IActionResult> GetBySlug(
//        [FromRoute, BindRequired] string slug)
//    {
//        if(!_slugService.TryDecode(slug, out var linkId)) return NotFound();
//        var link = await _db.ShareLinks.FirstOrDefaultAsync(x => x.Id == linkId);
//        if (link is null) return NotFound();

//        var permissions = await _db.ShareLinkPermissions
//            .Where(x => x.ShareLinkId == link.Id)
//            .Select(x => x.PermissionType)
//            .ToListAsync();

//        return Ok(new
//        {
//            slug,
//            link.IsRevoked,
//            permissions
//        });
//    }

//    [HttpPost("{slug}/revoke")]
//    public async Task<IActionResult> Revoke(string slug)
//    {
//        if (!_slugService.TryDecode(slug, out var linkId)) return NotFound();
//        var link = await _db.ShareLinks.FirstOrDefaultAsync(x => x.Id == linkId);
//        if (link is null) return NotFound();

//        link.IsRevoked = true;
//        await _db.SaveChangesAsync();

//        return NoContent();
//    }

//    [HttpPost("{slug}/commands/pause-resume")]
//    public async Task<IActionResult> PauseResume(string slug)
//        => await ExecuteCommand(slug, SharePermissionType.PauseResume, "pause-resume");

//    [HttpPost("{slug}/commands/next-track")]
//    public async Task<IActionResult> NextTrack(string slug)
//        => await ExecuteCommand(slug, SharePermissionType.NextTrack, "next-track");

//    private async Task<IActionResult> ExecuteCommand(string slug, SharePermissionType needed, string action)
//    {
//        if (!_slugService.TryDecode(slug, out var linkId)) return NotFound();
//        var link = await _db.ShareLinks.FirstOrDefaultAsync(x => x.Id == linkId);
//        if (link is null) return NotFound();
//        if (link.IsRevoked) return BadRequest("Link revoked");

//        var permissions = await _db.ShareLinkPermissions
//            .Where(x => x.ShareLinkId == link.Id)
//            .ToListAsync();

//        var allowed = PermissionEvaluator.HasPermission(permissions, needed);

//        _db.AccessLogs.Add(new AccessLog
//        {
//            ShareLinkId = link.Id,
//            Action = action,
//            Success = allowed
//        });

//        await _db.SaveChangesAsync();

//        if (!allowed) return Forbid();
//        return Ok(new { ok = true, mocked = true });
//    }
//}
