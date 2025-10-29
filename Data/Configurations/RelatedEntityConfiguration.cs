using PrivateEntityApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PrivateEntityApp.Data.Configurations;

public class RelatedEntityConfiguration: IEntityTypeConfiguration<RelatedEntity>
{
    public void Configure(EntityTypeBuilder<RelatedEntity> builder)
    {
        builder.HasKey(r => r.Id);
        builder.HasIndex(r => new { r.PrivateEntityId, r.RelatedEntityId }).IsUnique();
    }
}