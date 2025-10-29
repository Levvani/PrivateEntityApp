using PrivateEntityApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PrivateEntityApp.Data.Configurations;

public class PrivateEntityConfiguration: IEntityTypeConfiguration<PrivateEntity>
{
    public void Configure(EntityTypeBuilder<PrivateEntity> builder)
    {
        builder.HasKey(i => i.Id);
            
        builder.Property(i => i.FirstName)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(i => i.LastName)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(i => i.PersonalNumber)
            .IsRequired()
            .HasMaxLength(11);
            
        builder.Property(i => i.ImagePath)
            .HasMaxLength(500);
            
        builder.HasOne(i => i.City)
            .WithMany(c => c.PrivateEntities)
            .HasForeignKey(i => i.CityId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasMany(i => i.PhoneNumbers)
            .WithOne(p => p.PrivateEntity)
            .HasForeignKey(p => p.PrivateEntityId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(i => i.RelatedEntities)
            .WithOne(r => r.PrivateEntity)
            .HasForeignKey(r => r.PrivateEntityId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
