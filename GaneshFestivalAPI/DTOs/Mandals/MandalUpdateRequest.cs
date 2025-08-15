using System.ComponentModel.DataAnnotations;

namespace GaneshFestivalAPI.DTOs.Mandals;

public class MandalUpdateRequest
{
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Mandal name must be between 2 and 200 characters")]
    public string? MandalName { get; set; }
    
    [StringLength(4000, ErrorMessage = "Description cannot exceed 4000 characters")]
    public string? Description { get; set; }
    
    [StringLength(300, ErrorMessage = "Address cannot exceed 300 characters")]
    public string? Address { get; set; }
    
    [StringLength(150, ErrorMessage = "Area cannot exceed 150 characters")]
    public string? Area { get; set; }

    public List<MandalEventRequest>? Events { get; set; }
} 