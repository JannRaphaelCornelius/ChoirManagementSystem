using System.ComponentModel.DataAnnotations;

namespace ChoirManagementSystem.Models;

public class Schedule
{
    public int Id { get; set; }

    [Required]
    public DateTime PracticeDate { get; set; }

    [Required, StringLength(100)]
    public string Location { get; set; } = "";

    [Required, StringLength(200)]
    public string Material { get; set; } = "";

    public List<AttendanceRecord> AttendanceRecords { get; set; } = new();
}