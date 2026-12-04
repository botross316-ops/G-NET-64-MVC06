using gymmanagement.DAL.Date.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gymmanagement.DAL.Date.configuration
{
    internal class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name).HasMaxLength(50)
                .HasColumnType("varchar");

            builder.Property(x => x.Email).HasMaxLength(100)
               .HasColumnType("varchar");

            builder.HasIndex(x => x.Email).IsUnique();

            builder.HasIndex(x => x.Phone).IsUnique();

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint(name: "EmailCheck", sql: "Email LIKE '%_@_%._%'");
                tb.HasCheckConstraint(name: "phoneCheck", sql: "Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%'");
            });

            builder.OwnsOne(x => x.Adress, a =>
            {
                a.Property(x => x.Street).HasColumnName("Street").HasColumnType("varchar").HasMaxLength(30);
                a.Property(x => x.City).HasColumnName("City").HasColumnType("varchar").HasMaxLength(30);
                a.Property(x => x.Country).HasColumnName("Country").HasColumnType("varchar").HasMaxLength(30).HasDefaultValue("Egypt");
                a.Property(x => x.PostalCode).HasColumnName("PostalCode").HasDefaultValue(0);
                a.Property(x => x.BuildingNumber).HasColumnName("BuildingNumber").HasDefaultValue(0);
            });
        }
    }
}