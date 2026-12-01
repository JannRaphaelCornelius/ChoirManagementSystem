using ChoirManagementSystem.Data;
using ChoirManagementSystem.Dtos;
using ChoirManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace ChoirManagementSystem.Controllers;

[ApiController]
[Route("api/members")]
public class MembersApiController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public MembersApiController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET /api/members
    [HttpGet]
    public async Task<ActionResult<List<Member>>> GetAll()
    {
        return Ok(await _db.Members.AsNoTracking().OrderBy(m => m.NIM).ToListAsync());
    }

    // GET /api/members/{nim}
    [HttpGet("{nim}")]
    public async Task<ActionResult<Member>> GetByNim(string nim)
    {
        var member = await _db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.NIM == nim);
        return member is null
            ? NotFound(new { message = "Member not found." })
            : Ok(member);
    }

    // POST /api/members
    [HttpPost]
    public async Task<ActionResult<Member>> Create(MemberWriteRequest request)
    {
        if (await _db.Members.AnyAsync(m => m.NIM == request.NIM))
            return Conflict(new { message = "NIM already exists." });

        var member = new Member
        {
            NIM = request.NIM,
            FullName = request.FullName,
            VoiceType = request.VoiceType,
            IsActive = request.IsActive
        };

        _db.Members.Add(member);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsDuplicateKey(ex))
        {
            return Conflict(new { message = "NIM already exists." });
        }

        return CreatedAtAction(nameof(GetByNim), new { nim = member.NIM }, member);
    }

    // PUT /api/members/{nim}
    [HttpPut("{nim}")]
    public async Task<IActionResult> Update(string nim, MemberWriteRequest request)
    {
        if (nim != request.NIM)
            return BadRequest(new { message = "Route NIM must match body NIM." });

        var member = await _db.Members.FirstOrDefaultAsync(m => m.NIM == nim);
        if (member is null)
            return NotFound(new { message = "Member not found." });

        member.FullName = request.FullName;
        member.VoiceType = request.VoiceType;
        member.IsActive = request.IsActive;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/members/{nim}
    [HttpDelete("{nim}")]
    public async Task<IActionResult> Delete(string nim)
    {
        var member = await _db.Members.FirstOrDefaultAsync(m => m.NIM == nim);
        if (member is null)
            return NotFound(new { message = "Member not found." });

        _db.Members.Remove(member);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static bool IsDuplicateKey(DbUpdateException ex) =>
        ex.InnerException is MySqlException mysql && mysql.Number == 1062;
}