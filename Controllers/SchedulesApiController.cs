using ChoirManagementSystem.Data;
using ChoirManagementSystem.Dtos;
using ChoirManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChoirManagementSystem.Controllers;

[ApiController]
[Route("api/schedules")]
public class SchedulesApiController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public SchedulesApiController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET /api/schedules
    [HttpGet]
    public async Task<ActionResult<List<Schedule>>> GetAll()
    {
        return Ok(await _db.Schedules.AsNoTracking()
            .OrderBy(s => s.PracticeDate)
            .ToListAsync());
    }

    // GET /api/schedules/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Schedule>> GetById(int id)
    {
        var schedule = await _db.Schedules.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        return schedule is null
            ? NotFound(new { message = "Schedule not found." })
            : Ok(schedule);
    }

    // POST /api/schedules
    [HttpPost]
    public async Task<ActionResult<Schedule>> Create(ScheduleWriteRequest request)
    {
        var schedule = new Schedule
        {
            PracticeDate = request.PracticeDate,
            Location = request.Location,
            Material = request.Material
        };

        _db.Schedules.Add(schedule);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = schedule.Id }, schedule);
    }

    // PUT /api/schedules/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ScheduleWriteRequest request)
    {
        var schedule = await _db.Schedules.FirstOrDefaultAsync(s => s.Id == id);
        if (schedule is null)
            return NotFound(new { message = "Schedule not found." });

        schedule.PracticeDate = request.PracticeDate;
        schedule.Location = request.Location;
        schedule.Material = request.Material;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/schedules/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var schedule = await _db.Schedules.FirstOrDefaultAsync(s => s.Id == id);
        if (schedule is null)
            return NotFound(new { message = "Schedule not found." });

        _db.Schedules.Remove(schedule);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}