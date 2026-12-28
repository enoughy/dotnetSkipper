using HistoryService.Journal;
using Microsoft.EntityFrameworkCore;

public class ApplicationContext : DbContext
{
    public ApplicationContext(DbContextOptions<ApplicationContext> options)
        : base(options)
    {
        Database.EnsureCreated();
    }

    public DbSet<Journal> Journal { get; set; }
    public DbSet<JournalRecord> JournalRecords { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder
            .Entity<Journal>()
            .HasMany(j => j.DictionaryItems)
            .WithOne(r => r.Journal)
            .HasForeignKey("JournalId")
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<JournalRecord>().HasIndex(x => new { x.Day, x.TeacherId }).IsUnique();
        // modelBuilder.Entity<JournalStudent>()
        //     .HasOne<Journal>("_journal")
        //     .WithOne()
        //     .HasForeignKey<JournalStudent>("JournalId");
        //
        // modelBuilder.Entity<JournalTeacher>()
        //   .HasOne<Journal>("_journal")
        //   .WithOne()
        //   .HasForeignKey<JournalTeacher>("JournalId");
        //
    }
}
