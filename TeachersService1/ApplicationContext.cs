using Microsoft.EntityFrameworkCore;
using TeachersService1.AskStrategy;
using TeachersService1.Teacher;


public class ApplicationContext : DbContext
{
    public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
    {
        // Database.EnsureDeleted();
        Database.EnsureCreated();
    }

    public DbSet<IAskStrategy> strategies { get; set; }
    public DbSet<Teacher> Teachers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<IAskStrategy>()
                .HasDiscriminator<string>("Discriminator")
                .HasValue<AskStrategy1Impl>("Strategy1")
                .HasValue<AskStrategy2Impl>("Strategy2")
                .HasValue<AskStrategy3Impl>("Strategy3");

        modelBuilder.Entity<Teacher>()
            .HasOne(t => t._askStrategy)
            .WithMany()
            .HasForeignKey("AskStrategyId");

        // modelBuilder.ApplyConfigurationsFromAssembly(
        //                 typeof(TeacherConfiguration).Assembly);
    }

}
