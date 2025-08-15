using GaneshFestivalAPI.DTOs.Mandals;
using GaneshFestivalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GaneshFestivalAPI.Controllers.Admin;

[ApiController]
[Route("api/admin/[controller]")]
[Authorize(Roles = "Admin")]
public class MandalsController : ControllerBase
{
    private readonly IMandalService _mandalService;

    public MandalsController(IMandalService mandalService)
    {
        _mandalService = mandalService;
    }

    [HttpPost]
    public async Task<ActionResult<MandalResponse>> CreateMandal([FromForm] string mandalData, [FromForm] IFormFile[] images)
    {
        try
        {
            var request = System.Text.Json.JsonSerializer.Deserialize<MandalCreateRequest>(mandalData);
            if (request == null)
                return BadRequest(new { message = "Invalid mandal data" });

            var response = await _mandalService.CreateMandalAsync(request, images ?? Array.Empty<IFormFile>());
            return CreatedAtAction(nameof(GetMandal), new { id = response.MandalId }, response);
        }
        catch (System.Text.Json.JsonException)
        {
            return BadRequest(new { message = "Invalid JSON format" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MandalResponse>> GetMandal(int id)
    {
        var mandal = await _mandalService.GetMandalByIdAsync(id);
        if (mandal == null)
            return NotFound(new { message = "Mandal not found" });

        return Ok(mandal);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<MandalResponse>> UpdateMandal(int id, [FromBody] MandalUpdateRequest request)
    {
        try
        {
            var response = await _mandalService.UpdateMandalAsync(id, request);
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteMandal(int id)
    {
        var success = await _mandalService.DeleteMandalAsync(id);
        if (!success)
            return NotFound(new { message = "Mandal not found" });

        return NoContent();
    }

    [HttpPost("{id}/images")]
    public async Task<ActionResult<string[]>> AddImages(int id, [FromForm] IFormFile[] images)
    {
        try
        {
            var imagePaths = await _mandalService.AddImagesToMandalAsync(id, images ?? Array.Empty<IFormFile>());
            return Ok(imagePaths);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}/images/{imageId}")]
    public async Task<ActionResult> DeleteImage(int id, int imageId)
    {
        var success = await _mandalService.DeleteMandalImageAsync(id, imageId);
        if (!success)
            return NotFound(new { message = "Image not found" });

        return NoContent();
    }

    [HttpGet]
    public async Task<ActionResult<object>> GetMandals(
        [FromQuery] string? search,
        [FromQuery] string? area,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var (mandals, totalCount) = await _mandalService.GetMandalsAsync(search, area, page, pageSize);
        
        return Ok(new
        {
            mandals,
            totalCount,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
        });
    }
} 