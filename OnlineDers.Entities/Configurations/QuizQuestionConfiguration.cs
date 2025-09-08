using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace OnlineDers.Entities.Configurations
{
    public class QuizQuestionConfiguration : IEntityTypeConfiguration<QuizQuestion>
    {
        public void Configure(EntityTypeBuilder<QuizQuestion> builder)
        {
            builder.ToTable("QuizQuestions");
            builder.HasKey(q => q.Id);

            builder.Property(q => q.QuestionText).IsRequired().HasMaxLength(1000);
            builder.Property(q => q.OptionA).IsRequired().HasMaxLength(300);
            builder.Property(q => q.OptionB).IsRequired().HasMaxLength(300);
            builder.Property(q => q.OptionC).IsRequired().HasMaxLength(300);
            builder.Property(q => q.OptionD).IsRequired().HasMaxLength(300);
            builder.Property(q => q.CorrectOption).IsRequired().HasMaxLength(1);

            builder.HasOne(q => q.Course)
                   .WithMany(c => c.QuizQuestions)
                   .HasForeignKey(q => q.CourseId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}


