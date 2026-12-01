using System.ComponentModel.DataAnnotations;

namespace ChoirManagementSystem.Models;

public class AttendanceRecord
{
    public int Id { get; set; }

    [Required]
    public int MemberId { get; set; }
    public Member? Member { get; set; }

    [Required]
    public int ScheduleId { get; set; }
    public Schedule? Schedule { get; set; }

    [Required, StringLength(20)]
    public string Status { get; set; } = "Hadir"; // Hadir, Izin, Sakit, Alpa

    [StringLength(255)]
    public string? DisciplineNote { get; set; }
}