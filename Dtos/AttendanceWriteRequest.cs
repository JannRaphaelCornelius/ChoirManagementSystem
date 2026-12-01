using System.ComponentModel.DataAnnotations;

namespace ChoirManagementSystem.Dtos;

public class AttendanceWriteRequest
{
    [Required]
    public int MemberId { get; set; }

    [Required]
    public int ScheduleId { get; set; }

    [Required, StringLength(20)]
    public string Status { get; set; } = "Hadir"; // Hadir, Izin, Sakit, Alpa

    [StringLength(255)]
    public string? DisciplineNote { get; set; }
}