using CityBreaks.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Data.Configurations
{
    public class CountryConfiguration : IEntityTypeConfiguration<Country>
    {
        public void Configure(EntityTypeBuilder<Country> builder)
        {
            builder.ToTable("Countries");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.CountryCode)
                   .IsRequired()
                   .HasMaxLength(2)
                   .HasColumnName("CountryCode");

            builder.Property(c => c.CountryName)
                   .IsRequired()
                   .HasMaxLength(100)
                   .HasColumnName("CountryName");

            builder.HasMany(c => c.Cities)
                   .WithOne(c => c.Country)
                   .HasForeignKey(c => c.CountryId);

            builder.HasData(
                new Country
                {
                    Id = 1,
                    CountryCode = "EU",
                    CountryName = "Estados Unidos"
                },
                new Country
                {
                    Id = 2,
                    CountryCode = "BR",
                    CountryName = "Brasil"
                }
            );
        }
    }
}
