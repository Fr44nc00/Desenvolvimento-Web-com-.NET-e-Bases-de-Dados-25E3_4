using CityBreaks.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Data.Configurations
{
    public class PropertyConfiguration : IEntityTypeConfiguration<Property>
    {
        public void Configure(EntityTypeBuilder<Property> builder)
        {
            builder.ToTable("Properties");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                   .IsRequired()
                   .HasMaxLength(120)
                   .HasColumnName("Name");

            builder.Property(p => p.PricePerNight)
                   .HasColumnType("decimal(10,2)")
                   .HasColumnName("PricePerNight");

            builder.Property(p => p.CityId)
                   .HasColumnName("CityId");

            builder.HasOne(p => p.City)
                   .WithMany(c => c.Properties)
                   .HasForeignKey(p => p.CityId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new Property
                {
                    Id = 1,
                    Name = "Hotel Central",
                    PricePerNight = 250.00m,
                    CityId = 1
                },
                new Property
                {
                    Id = 2,
                    Name = "Pousada da Praia",
                    PricePerNight = 180.00m,
                    CityId = 2
                },
                new Property
                {
                    Id = 3,
                    Name = "Pousada Belamar",
                    PricePerNight = 200.00m,
                    CityId = 3
                }
            );
        }
    }
}
