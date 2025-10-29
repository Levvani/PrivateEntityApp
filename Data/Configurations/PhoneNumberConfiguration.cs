using PrivateEntityApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PrivateEntityApp.Data.Configurations;

public class PhoneNumberConfiguration: IEntityTypeConfiguration<PhoneNumber>
{
    public void Configure(EntityTypeBuilder<PhoneNumber> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Number).IsRequired().HasMaxLength(50);
    }
}