using HelpDesk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpDesk.Persistence.Configurations;

internal class CategoryConfig : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(prop => prop.Name).HasMaxLength(100).IsRequired();

        builder.HasIndex(c => c.Name).IsUnique();

        builder.Property(prop => prop.Description).HasMaxLength(300).IsRequired();
    }
}
