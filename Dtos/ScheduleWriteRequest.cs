using System.ComponentModel.DataAnnotations;

namespace ChoirManagementSystem.Dtos;

public class ScheduleWriteRequest
{
    [Required]
    public DateTime PracticeDate { get; set; }

    [Required, StringLength(100)]
    public string Location { get; set; } = "";

    [Required, StringLength(200)]
    public string Material { get; set; } = "";
}