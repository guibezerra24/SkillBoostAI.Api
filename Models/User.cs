namespace SkillBoostAI.Api.Models;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = "Novo Usuário";
    public string Email { get; set; } = "usuario@skillboost.ai";
    public string CareerGoal { get; set; } = "Transição de carreira para tecnologia";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Enrollment>? Enrollments { get; set; }
}
