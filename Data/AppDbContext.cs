using Microsoft.EntityFrameworkCore;
using SkillBoostAI.Api.Models;
using System;

namespace SkillBoostAI.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ----------------------------
            // RELACIONAMENTOS
            // ----------------------------

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.User)
                .WithMany(u => u.Enrollments)
                .HasForeignKey(e => e.UserId);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId);

            // ----------------------------
            // SEED — DADOS TEMÁTICOS
            // ----------------------------

            var baseDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // USERS (profissionais)
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FullName = "Ana Silva",
                    Email = "ana.silva@skillboost.ai",
                    CareerGoal = "Migrar para área de Ciência de Dados",
                    CreatedAt = baseDate
                },
                new User
                {
                    Id = 2,
                    FullName = "Bruno Oliveira",
                    Email = "bruno.oliveira@skillboost.ai",
                    CareerGoal = "Aprender IA Generativa para automatizar tarefas do dia a dia",
                    CreatedAt = baseDate.AddDays(1)
                },
                new User
                {
                    Id = 3,
                    FullName = "Carla Souza",
                    Email = "carla.souza@skillboost.ai",
                    CareerGoal = "Desenvolver soft skills para liderar times híbridos",
                    CreatedAt = baseDate.AddDays(2)
                }
            );

            // COURSES (trilhas de upskilling / reskilling)
            modelBuilder.Entity<Course>().HasData(
                new Course
                {
                    Id = 1,
                    Title = "Fundamentos de IA no Trabalho",
                    Description = "Introdução à Inteligência Artificial aplicada ao ambiente corporativo.",
                    Level = "Beginner",
                    DurationHours = 6,
                    SkillTag = "IA & Automação",
                    CreatedAt = baseDate
                },
                new Course
                {
                    Id = 2,
                    Title = "Automação de Processos com Python",
                    Description = "Criação de scripts para automatizar rotinas repetitivas no trabalho.",
                    Level = "Intermediate",
                    DurationHours = 10,
                    SkillTag = "Automação",
                    CreatedAt = baseDate.AddDays(1)
                },
                new Course
                {
                    Id = 3,
                    Title = "Data Literacy para Profissionais",
                    Description = "Como ler, interpretar e usar dados para tomar decisões melhores.",
                    Level = "Beginner",
                    DurationHours = 8,
                    SkillTag = "Dados",
                    CreatedAt = baseDate.AddDays(2)
                },
                new Course
                {
                    Id = 4,
                    Title = "Soft Skills para o Futuro do Trabalho",
                    Description = "Comunicação, colaboração e adaptabilidade em times remotos e híbridos.",
                    Level = "Beginner",
                    DurationHours = 4,
                    SkillTag = "Soft Skills",
                    CreatedAt = baseDate.AddDays(3)
                },
                new Course
                {
                    Id = 5,
                    Title = "Ética e Responsabilidade em IA",
                    Description = "Como usar IA de forma ética, transparente e responsável.",
                    Level = "Advanced",
                    DurationHours = 5,
                    SkillTag = "IA & Ética",
                    CreatedAt = baseDate.AddDays(4)
                }
            );

            // ENROLLMENTS (jornada de aprendizado)
            modelBuilder.Entity<Enrollment>().HasData(
                new Enrollment
                {
                    Id = 1,
                    UserId = 1,   // Ana
                    CourseId = 1, // Fundamentos de IA no Trabalho
                    EnrolledAt = baseDate.AddDays(5)
                },
                new Enrollment
                {
                    Id = 2,
                    UserId = 1,   // Ana
                    CourseId = 3, // Data Literacy
                    EnrolledAt = baseDate.AddDays(6)
                },
                new Enrollment
                {
                    Id = 3,
                    UserId = 2,   // Bruno
                    CourseId = 2, // Automação com Python
                    EnrolledAt = baseDate.AddDays(5)
                },
                new Enrollment
                {
                    Id = 4,
                    UserId = 2,   // Bruno
                    CourseId = 5, // Ética em IA
                    EnrolledAt = baseDate.AddDays(7)
                },
                new Enrollment
                {
                    Id = 5,
                    UserId = 3,   // Carla
                    CourseId = 4, // Soft Skills
                    EnrolledAt = baseDate.AddDays(5)
                }
            );
        }
    }
}
