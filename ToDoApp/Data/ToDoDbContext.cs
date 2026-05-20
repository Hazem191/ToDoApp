using Microsoft.EntityFrameworkCore;
using ToDoApp.Model;

namespace ToDoApp.Data
{
    public class ToDoDbContext:DbContext
    {
        public ToDoDbContext(DbContextOptions<ToDoDbContext> options)
           : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem
                {
                    Id = 1,
                    Title = "Build Web App",
                    Description = "This is an example of a high priority task",
                    DueDate = new DateTime(2026, 5, 13),
                    Priority = PriorityLevel.High,
                    IsCompleted = false,
                    CreatedAt = new DateTime(2026, 5, 12)

                },
                new TaskItem
                {
                    Id = 2,
                    Title = "Deploy Web App in Azure",
                    Description = "This is an example of a medium priority task",
                    DueDate = new DateTime(2026, 5, 13),
                    Priority = PriorityLevel.Medium,
                    IsCompleted = false,
                    CreatedAt = new DateTime(2026, 5, 12)
                }
            );
        }
        public DbSet<TaskItem> Tasks { get; set; }

    }
}
