using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachersService.AskStrategy;
using TeachersService.Teacher;

public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne<IAskStrategy>("_askStrategy").WithOne().HasForeignKey<Teacher>("AskStrategyId");
    }

}
