using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillBoostAI.Api.Data;
using SkillBoostAI.Api.Models;

namespace SkillBoostAI.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/v1/users
    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetUsers()
    {
        var users = await _db.Users.AsNoTracking().ToListAsync();
        return Ok(users);
    }

    // GET: api/v1/users/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<User>> GetUser(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();
        return Ok(user);
    }

    // POST: api/v1/users
    [HttpPost]
    public async Task<ActionResult<User>> PostUser(User user)
    {
        user.CreatedAt = DateTime.UtcNow;
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        // Location: /api/v1/users/{id}
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }

    // PUT: api/v1/users/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutUser(int id, User update)
    {
        if (id != update.Id) return BadRequest();

        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        user.FullName = update.FullName;
        user.Email = update.Email;
        user.CareerGoal = update.CareerGoal;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/v1/users/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
