using Microsoft.EntityFrameworkCore;
using Quizmon.Domain.Entities;

namespace Quizmon.Persistence.DatabaseContext
{
    public class QuizmonDbContext : DbContext
    {
        public QuizmonDbContext(DbContextOptions<QuizmonDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Quiz> Quizzes { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique(); 
                entity.Property(e => e.Username).HasMaxLength(50).IsRequired();
            });

            modelBuilder.Entity<Quiz>(entity =>
            {
                entity.HasOne(q => q.User)
                      .WithMany(u => u.Quizzes)
                      .HasForeignKey(q => q.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Plan>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)").IsRequired();
            });

            modelBuilder.Entity<Subscription>(entity =>
            {
                entity.HasOne(s => s.Plan)
                      .WithMany(p => p.Subscriptions)
                      .HasForeignKey(s => s.PlanId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}