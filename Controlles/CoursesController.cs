using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillBoostAI.Api.Data;
using SkillBoostAI.Api.Models;

namespace SkillBoostAI.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CoursesController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/v1/courses?skillTag=IA
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Course>>> GetCourses([FromQuery] string? skillTag)
    {
        var query = _db.Courses.AsQueryable();

        if (!string.IsNullOrWhiteSpace(skillTag))
        {
            query = query.Where(c => c.SkillTag.ToLower().Contains(skillTag.ToLower()));
        }

        var list = await query.AsNoTracking().ToListAsync();
        return Ok(list);
    }

    // GET: api/v1/courses/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Course>> GetCourse(int id)
    {
        var course = await _db.Courses.FindAsync(id);
        if (course == null) return NotFound();
        return Ok(course);
    }

    // POST: api/v1/courses
    [HttpPost]
    public async Task<ActionResult<Course>> PostCourse(Course course)
    {
        course.CreatedAt = DateTime.UtcNow;
        _db.Courses.Add(course);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, course);
    }

    // PUT: api/v1/courses/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutCourse(int id, Course update)
    {
        if (id != update.Id) return BadRequest();

        var course = await _db.Courses.FindAsync(id);
        if (course == null) return NotFound();

        course.Title = update.Title;
        course.Description = update.Description;
        course.Level = update.Level;
        course.DurationHours = update.DurationHours;
        course.SkillTag = update.SkillTag;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/v1/courses/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var course = await _db.Courses.FindAsync(id);
        if (course == null) return NotFound();

        _db.Courses.Remove(course);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
