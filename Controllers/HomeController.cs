using System.Diagnostics;
using ChoirManagementSystem.Data;
using ChoirManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChoirManagementSystem.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalMembers = await _db.Members.CountAsync(m => m.IsActive);
        ViewBag.TotalSchedules = await _db.Schedules.CountAsync();
        ViewBag.TotalRecords = await _db.AttendanceRecords.CountAsync();
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}