using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace OnlineDers.Entities.Configurations
{
    public class ErrorLogConfiguration : IEntityTypeConfiguration<ErrorLog>
    {
        public void Configure(EntityTypeBuilder<ErrorLog> builder)
        {
            builder.ToTable("ErrorLogs");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Message).HasMaxLength(2000).IsRequired();
            builder.Property(e => e.StackTrace).HasColumnType("nvarchar(max)");
            builder.Property(e => e.Endpoint).HasMaxLength(400);
            builder.Property(e => e.Method).HasMaxLength(10);
            builder.Property(e => e.TraceId).HasMaxLength(128);
            builder.Property(e => e.LoggedAt).IsRequired();

            builder.HasIndex(e => e.LoggedAt);
            builder.HasIndex(e => new { e.Endpoint, e.LoggedAt });

            builder.HasOne(e => e.User)
                   .WithMany()
                   .HasForeignKey(e => e.UserId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}


