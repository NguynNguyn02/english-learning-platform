using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnglishLearning.Domain.Models.Configurations;

public class TopicConfiguration : IEntityTypeConfiguration<Topic>
{
    public void Configure(EntityTypeBuilder<Topic> entity)
    {
        entity.ToTable("Topic");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
        entity.Property(e => e.Name).HasMaxLength(255).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(1000);

        entity.HasIndex(e => e.Name).IsUnique();
    }
}
