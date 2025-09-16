using CityBreaks.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Data.Configurations
{
    public class CityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> builder)
        {
            builder.ToTable("Cities");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(80)
                   .HasColumnName("Name");

            builder.Property(c => c.CountryId)
                   .HasColumnName("CountryId");

            builder.HasMany(c => c.Properties)
                   .WithOne(p => p.City)
                   .HasForeignKey(p => p.CityId);

            builder.HasOne(c => c.Country)
                   .WithMany(c => c.Cities)
                   .HasForeignKey(c => c.CountryId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new City
                {
                    Id = 1,
                    Name = "Rio das Ostras",
                    CountryId = 2
                },
                new City
                {
                    Id = 2,
                    Name = "Rio de Janeiro",
                    CountryId = 2
                },
                new City
                {
                    Id = 3,
                    Name = "São Paulo",
                    CountryId = 2
                },
                new City
                {
                    Id = 4,
                    Name = "Recife",
                    CountryId = 2
                }
            );
        }
    }
}
