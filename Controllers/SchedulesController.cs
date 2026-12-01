using ChoirManagementSystem.Data;
using ChoirManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChoirManagementSystem.Controllers;

public class SchedulesController : Controller
{
    private readonly ApplicationDbContext _db;

    public SchedulesController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index() =>
        View(await _db.Schedules.OrderBy(s => s.PracticeDate).ToListAsync());

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Schedule schedule)
    {
        if (!ModelState.IsValid) return View(schedule);
        _db.Add(schedule);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var schedule = await _db.Schedules.FindAsync(id);
        return schedule is null ? NotFound() : View(schedule);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Schedule schedule)
    {
        if (id != schedule.Id) return NotFound();
        if (!ModelState.IsValid) return View(schedule);
        _db.Update(schedule);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var schedule = await _db.Schedules.FirstOrDefaultAsync(s => s.Id == id);
        return schedule is null ? NotFound() : View(schedule);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var schedule = await _db.Schedules.FindAsync(id);
        if (schedule is not null)
        {
            _db.Schedules.Remove(schedule);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}