using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillBoostAI.Api.Data;
using SkillBoostAI.Api.Models;

namespace SkillBoostAI.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public EnrollmentsController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/v1/enrollments/by-user/1
    [HttpGet("by-user/{userId:int}")]
    public async Task<ActionResult<IEnumerable<object>>> GetByUser(int userId)
    {
        var list = await _db.Enrollments
            .Include(e => e.Course)
            .Where(e => e.UserId == userId)
            .Select(e => new
            {
                e.Id,
                e.UserId,
                e.CourseId,
                CourseTitle = e.Course!.Title,
                e.EnrolledAt
            })
            .ToListAsync();

        return Ok(list);
    }

    // POST: api/v1/enrollments
    [HttpPost]
    public async Task<ActionResult> Enroll(int userId, int courseId)
    {
        var exists = await _db.Enrollments.AnyAsync(e =>
            e.UserId == userId && e.CourseId == courseId);

        if (exists) return Conflict("User already enrolled in this course.");

        var enrollment = new Enrollment
        {
            UserId = userId,
            CourseId = courseId
        };

        _db.Enrollments.Add(enrollment);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetByUser), new { userId }, null);
    }
}
