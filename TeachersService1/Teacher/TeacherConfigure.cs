using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeachersService1.AskStrategy;
using TeachersService1.Teacher;

public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne<IAskStrategy>("_askStrategy").WithOne().HasForeignKey<Teacher>("AskStrategyId");
    }

}
