using GaneshFestivalAPI.DTOs.Mandals;
using GaneshFestivalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GaneshFestivalAPI.Controllers.Public;

[ApiController]
[Route("api/public/[controller]")]
[AllowAnonymous]
public class PublicMandalsController : ControllerBase
{
    private readonly IMandalService _mandalService;
    private readonly IViewLikeService _viewLikeService;
    private readonly IAdvertisementService _advertisementService;

    public PublicMandalsController(
        IMandalService mandalService,
        IViewLikeService viewLikeService,
        IAdvertisementService advertisementService)
    {
        _mandalService = mandalService;
        _viewLikeService = viewLikeService;
        _advertisementService = advertisementService;
    }

    [HttpGet]
    public async Task<ActionResult<object>> GetMandals(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 24,
        [FromQuery] string? search,
        [FromQuery] string? area)
    {
        var (mandals, totalCount) = await _mandalService.GetMandalsAsync(search, area, page, pageSize);
        
        // Create simplified response for public view
        var publicMandals = mandals.Select(m => new
        {
            m.MandalId,
            m.MandalName,
            coverImage = m.Images.FirstOrDefault()?.ImagePath,
            m.LikeCount,
            m.ViewCount,
            m.Area
        }).ToList();
        
        return Ok(new
        {
            mandals = publicMandals,
            totalCount,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MandalResponse>> GetMandal(int id, [FromHeader(Name = "User-Identifier")] string? userIdentifier)
    {
        var mandal = await _mandalService.GetMandalByIdAsync(id);
        if (mandal == null)
            return NotFound(new { message = "Mandal not found" });

        // Record view if user identifier is provided
        if (!string.IsNullOrEmpty(userIdentifier))
        {
            await _viewLikeService.RecordViewAsync(id, userIdentifier);
        }

        return Ok(mandal);
    }

    [HttpPost("{id}/like")]
    public async Task<ActionResult<object>> ToggleLike(int id, [FromBody] LikeRequest request)
    {
        if (string.IsNullOrEmpty(request.UserIdentifier))
            return BadRequest(new { message = "User identifier is required" });

        var isLiked = await _viewLikeService.ToggleLikeAsync(id, request.UserIdentifier);
        var likeCount = await _viewLikeService.GetLikeCountAsync(id);

        return Ok(new
        {
            isLiked,
            likeCount
        });
    }

    [HttpGet("ads/top")]
    public async Task<ActionResult<List<string>>> GetTopAds()
    {
        var imagePaths = await _advertisementService.GetTopAdvertisementImagesAsync();
        return Ok(imagePaths);
    }

    [HttpGet("advertisements")]
    public async Task<ActionResult<List<object>>> GetAdvertisements()
    {
        try
        {
            var advertisements = await _advertisementService.GetAllAdvertisementsWithImagesAsync();
            return Ok(advertisements);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Failed to retrieve advertisements", error = ex.Message });
        }
    }
}

public class LikeRequest
{
    public string UserIdentifier { get; set; } = string.Empty;
} 