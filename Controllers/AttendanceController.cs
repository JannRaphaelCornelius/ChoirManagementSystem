using ChoirManagementSystem.Data;
using ChoirManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ChoirManagementSystem.Controllers;

public class AttendanceController : Controller
{
    private readonly ApplicationDbContext _db;

    public AttendanceController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.MemberMap = await _db.Members.ToDictionaryAsync(m => m.Id, m => $"{m.NIM} - {m.FullName}");
        ViewBag.ScheduleMap = await _db.Schedules.ToDictionaryAsync(s => s.Id, s => $"{s.PracticeDate:dd MMM yyyy HH:mm} ({s.Material})");
        return View(await _db.AttendanceRecords.OrderByDescending(a => a.Id).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await PopulateDropdowns();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AttendanceRecord record)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdowns(record.MemberId, record.ScheduleId);
            return View(record);
        }
        _db.Add(record);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var record = await _db.AttendanceRecords.FindAsync(id);
        if (record is null) return NotFound();
        await PopulateDropdowns(record.MemberId, record.ScheduleId);
        return View(record);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AttendanceRecord record)
    {
        if (id != record.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            await PopulateDropdowns(record.MemberId, record.ScheduleId);
            return View(record);
        }
        _db.Update(record);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var record = await _db.AttendanceRecords.FirstOrDefaultAsync(a => a.Id == id);
        return record is null ? NotFound() : View(record);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var record = await _db.AttendanceRecords.FindAsync(id);
        if (record is not null)
        {
            _db.AttendanceRecords.Remove(record);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdowns(int? memberId = null, int? scheduleId = null)
    {
        var members = await _db.Members.OrderBy(m => m.FullName)
            .Select(m => new { m.Id, Label = $"{m.NIM} - {m.FullName}" }).ToListAsync();
        var schedules = await _db.Schedules.OrderBy(s => s.PracticeDate)
            .Select(s => new { s.Id, Label = $"{s.PracticeDate:dd MMM yyyy HH:mm} - {s.Material}" }).ToListAsync();

        ViewBag.Members = new SelectList(members, "Id", "Label", memberId);
        ViewBag.Schedules = new SelectList(schedules, "Id", "Label", scheduleId);
    }
}