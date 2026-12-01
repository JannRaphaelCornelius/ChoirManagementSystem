using System.ComponentModel.DataAnnotations;

namespace ChoirManagementSystem.Models;

public class Member
{
    public int Id { get; set; }

    [Required, StringLength(20)]
    public string NIM { get; set; } = "";

    [Required, StringLength(120)]
    public string FullName { get; set; } = "";

    [Required, StringLength(20)]
    public string VoiceType { get; set; } = ""; // Soprano, Alto, Tenor, Bass

    public bool IsActive { get; set; } = true;

    public List<AttendanceRecord> AttendanceRecords { get; set; } = new();
}