using System.ComponentModel.DataAnnotations;

namespace RoomBookingApi.Models;

public class Reservation : IValidatableObject
{
    public int Id { get; set; }
    
    public int RoomId { get; set; }
    
    [Required(ErrorMessage = "Pole OrganizerName nie może być puste.")]
    public string OrganizerName { get; set; }
    
    [Required(ErrorMessage = "Pole Topic nie może być puste.")]
    public string Topic { get; set; }
    
    public DateTime Date { get; set; }
    
    public TimeSpan StartTime { get; set; }
    
    public TimeSpan EndTime { get; set; }
    
    public string Status { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndTime <= StartTime)
        {
            yield return new ValidationResult(
                "Czas zakończenia (EndTime) musi być późniejszy niż czas rozpoczęcia (StartTime).",
                new[] { nameof(EndTime) });
        }
    }
}