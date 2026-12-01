using ChoirManagementSystem.Data;
using ChoirManagementSystem.Dtos;
using ChoirManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChoirManagementSystem.Controllers;

[ApiController]
[Route("api/attendance")]
public class AttendanceApiController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public AttendanceApiController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET /api/attendance (Sudah JOIN dengan tabel Members & Schedules)
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var records = await _db.AttendanceRecords
            .AsNoTracking()
            .Include(a => a.Member)
            .Include(a => a.Schedule)
            .OrderByDescending(a => a.Schedule!.PracticeDate)
            .Select(a => new
            {
                a.Id,
                a.MemberId,
                MemberNIM = a.Member!.NIM,
                MemberName = a.Member.FullName,
                a.ScheduleId,
                a.Schedule!.PracticeDate,
                a.Schedule.Location,
                a.Status,
                a.DisciplineNote
            })
            .ToListAsync();

        return Ok(records);
    }

    // GET /api/attendance/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var record = await _db.AttendanceRecords
            .AsNoTracking()
            .Include(a => a.Member)
            .Include(a => a.Schedule)
            .Where(a => a.Id == id)
            .Select(a => new
            {
                a.Id,
                a.MemberId,
                MemberNIM = a.Member!.NIM,
                MemberName = a.Member.FullName,
                a.ScheduleId,
                a.Schedule!.PracticeDate,
                a.Schedule.Location,
                a.Status,
                a.DisciplineNote
            })
            .FirstOrDefaultAsync();

        return record is null
            ? NotFound(new { message = "Attendance record not found." })
            : Ok(record);
    }

    // POST /api/attendance
    [HttpPost]
    public async Task<IActionResult> Create(AttendanceWriteRequest request)
    {
        if (!await _db.Members.AnyAsync(m => m.Id == request.MemberId))
            return BadRequest(new { message = "Invalid MemberId." });

        if (!await _db.Schedules.AnyAsync(s => s.Id == request.ScheduleId))
            return BadRequest(new { message = "Invalid ScheduleId." });

        var record = new AttendanceRecord
        {
            MemberId = request.MemberId,
            ScheduleId = request.ScheduleId,
            Status = request.Status,
            DisciplineNote = request.DisciplineNote
        };

        _db.AttendanceRecords.Add(record);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = record.Id }, record);
    }

    // PUT /api/attendance/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, AttendanceWriteRequest request)
    {
        var record = await _db.AttendanceRecords.FirstOrDefaultAsync(a => a.Id == id);
        if (record is null)
            return NotFound(new { message = "Attendance record not found." });

        if (!await _db.Members.AnyAsync(m => m.Id == request.MemberId))
            return BadRequest(new { message = "Invalid MemberId." });

        if (!await _db.Schedules.AnyAsync(s => s.Id == request.ScheduleId))
            return BadRequest(new { message = "Invalid ScheduleId." });

        record.MemberId = request.MemberId;
        record.ScheduleId = request.ScheduleId;
        record.Status = request.Status;
        record.DisciplineNote = request.DisciplineNote;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/attendance/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var record = await _db.AttendanceRecords.FirstOrDefaultAsync(a => a.Id == id);
        if (record is null)
            return NotFound(new { message = "Attendance record not found." });

        _db.AttendanceRecords.Remove(record);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}