using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace OnlineDers.Entities.Configurations
{
    public class CourseCommentConfiguration : IEntityTypeConfiguration<CourseComment>
    {
        public void Configure(EntityTypeBuilder<CourseComment> builder)
        {
            builder.ToTable("CourseComments");
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Rating).IsRequired();
            builder.Property(c => c.CommentText).IsRequired().HasMaxLength(1000);
            builder.HasIndex(c => new { c.CourseId, c.StudentId }).IsUnique();

            builder.HasOne(c => c.Course)
                   .WithMany(c => c.CourseComments)
                   .HasForeignKey(c => c.CourseId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.Student)
                   .WithMany()
                   .HasForeignKey(c => c.StudentId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}


