using System.ComponentModel.DataAnnotations;

namespace RoomBookingApi.Models;

public class Room
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Pole Name nie może być puste.")]
    public string Name { get; set; }
    
    [Required(ErrorMessage = "Pole BuildingCode nie może być puste.")]
    public string BuildingCode { get; set; }
    
    public int Floor { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "Pojemność (Capacity) musi być większa od zera.")]
    public int Capacity { get; set; }
    
    public bool HasProjector { get; set; }
    
    public bool IsActive { get; set; }
}