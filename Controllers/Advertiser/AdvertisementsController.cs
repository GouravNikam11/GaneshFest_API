using GaneshFestivalAPI.DTOs.Advertisements;
using GaneshFestivalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GaneshFestivalAPI.Controllers.Advertiser;

[ApiController]
[Route("api/advertiser/[controller]")]
[Authorize(Roles = "Advertiser")]
public class AdvertisementsController : ControllerBase
{
    private readonly IAdvertisementService _advertisementService;

    public AdvertisementsController(IAdvertisementService advertisementService)
    {
        _advertisementService = advertisementService;
    }

    private int GetAdvertiserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out var advertiserId))
            throw new UnauthorizedAccessException("Invalid user ID");
        return advertiserId;
    }

    [HttpPost("ads")]
    public async Task<ActionResult<AdvertisementResponse>> CreateAdvertisement([FromForm] string advertisementData, [FromForm] IFormFile[] images)
    {
        try
        {
            var request = System.Text.Json.JsonSerializer.Deserialize<AdvertisementCreateRequest>(advertisementData);
            if (request == null)
                return BadRequest(new { message = "Invalid advertisement data" });

            var advertiserId = GetAdvertiserId();
            var response = await _advertisementService.CreateAdvertisementAsync(request, images ?? Array.Empty<IFormFile>(), advertiserId);
            return CreatedAtAction(nameof(GetAdvertisement), new { id = response.AdvertisementId }, response);
        }
        catch (System.Text.Json.JsonException)
        {
            return BadRequest(new { message = "Invalid JSON format" });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpGet("ads/{id}")]
    public async Task<ActionResult<AdvertisementResponse>> GetAdvertisement(int id)
    {
        try
        {
            var advertiserId = GetAdvertiserId();
            var advertisement = await _advertisementService.GetAdvertisementByIdAsync(id, advertiserId);
            if (advertisement == null)
                return NotFound(new { message = "Advertisement not found" });

            return Ok(advertisement);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpPut("ads/{id}")]
    public async Task<ActionResult<AdvertisementResponse>> UpdateAdvertisement(int id, [FromBody] AdvertisementUpdateRequest request)
    {
        try
        {
            var advertiserId = GetAdvertiserId();
            var response = await _advertisementService.UpdateAdvertisementAsync(id, request, advertiserId);
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpDelete("ads/{id}")]
    public async Task<ActionResult> DeleteAdvertisement(int id)
    {
        try
        {
            var advertiserId = GetAdvertiserId();
            var success = await _advertisementService.DeleteAdvertisementAsync(id, advertiserId);
            if (!success)
                return NotFound(new { message = "Advertisement not found" });

            return NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpPost("ads/{id}/images")]
    public async Task<ActionResult<string[]>> AddImages(int id, [FromForm] IFormFile[] images)
    {
        try
        {
            var advertiserId = GetAdvertiserId();
            var imagePaths = await _advertisementService.AddImagesToAdvertisementAsync(id, images ?? Array.Empty<IFormFile>(), advertiserId);
            return Ok(imagePaths);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpDelete("ads/{id}/images/{imageId}")]
    public async Task<ActionResult> DeleteImage(int id, int imageId)
    {
        try
        {
            var advertiserId = GetAdvertiserId();
            var success = await _advertisementService.DeleteAdvertisementImageAsync(id, imageId, advertiserId);
            if (!success)
                return NotFound(new { message = "Image not found" });

            return NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpGet("ads")]
    public async Task<ActionResult<object>> GetAdvertisements(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        try
        {
            var advertiserId = GetAdvertiserId();
            var (advertisements, totalCount) = await _advertisementService.GetAdvertisementsAsync(advertiserId, page, pageSize);
            
            return Ok(new
            {
                advertisements,
                totalCount,
                page,
                pageSize,
                totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }
} 