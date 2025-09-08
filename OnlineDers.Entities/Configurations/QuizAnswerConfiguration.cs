using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace OnlineDers.Entities.Configurations
{
    public class QuizAnswerConfiguration : IEntityTypeConfiguration<QuizAnswer>
    {
        public void Configure(EntityTypeBuilder<QuizAnswer> builder)
        {
            builder.ToTable("QuizAnswers");
            builder.HasKey(a => a.Id);

            builder.Property(a => a.SelectedOption).IsRequired().HasMaxLength(1);

            builder.HasIndex(a => new { a.QuizQuestionId, a.StudentId }).IsUnique();

            builder.HasOne(a => a.QuizQuestion)
                   .WithMany(q => q.QuizAnswers)
                   .HasForeignKey(a => a.QuizQuestionId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(a => a.Student)
                   .WithMany()
                   .HasForeignKey(a => a.StudentId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}


