using Microsoft.EntityFrameworkCore;
using CodebridgeTestTask.Data.Entities;

namespace CodebridgeTestTask.Data.Context
{
    public class CodebridgeTestTaskContext : DbContext
    {
        public CodebridgeTestTaskContext(DbContextOptions<CodebridgeTestTaskContext> options) : base(options) { }
        public virtual DbSet<Dog> Dogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Dog>().HasData(
                new Dog
                {
                    DogId = 1,
                    Name = "Neo",
                    Color = "red & amber",
                    TailLength = 22,
                    Weight = 32
                },
                new Dog
                {
                    DogId = 2,
                    Name = "Jessy",
                    Color = "black & white",
                    TailLength = 7,
                    Weight = 14
                }
            );
        }
    }
}
