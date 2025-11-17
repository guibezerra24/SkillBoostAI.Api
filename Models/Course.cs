namespace SkillBoostAI.Api.Models;

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = "Curso de IA para Iniciantes";
    public string Description { get; set; } = "Aprenda os fundamentos de Inteligência Artificial aplicados ao mercado de trabalho moderno.";
    public string Level { get; set; } = "Beginner"; // Beginner, Intermediate, Advanced
    public string SkillTag { get; set; } = "IA, LLM, Automação";
    public int DurationHours { get; set; } = 12;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Enrollment>? Enrollments { get; set; }
}
