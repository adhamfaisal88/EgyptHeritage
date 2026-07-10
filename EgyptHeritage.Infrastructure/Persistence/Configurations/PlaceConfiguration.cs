using EgyptHeritage.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Infrastructure.Persistence.Configurations
{
    public class PlaceConfiguration : IEntityTypeConfiguration<Place>
    {
        public void Configure(EntityTypeBuilder<Place> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.NameAr).IsRequired().HasMaxLength(200);
            builder.Property(p => p.NameEn).IsRequired().HasMaxLength(200);
            builder.Property(p => p.City).IsRequired().HasMaxLength(100);

            builder.HasOne(p => p.Category)
                   .WithMany(c => c.Places)
                   .HasForeignKey(p => p.CategoryId);

            builder.HasMany(p => p.Audios)
                   .WithOne(a => a.Place)
                   .HasForeignKey(a => a.PlaceId);

            builder.HasMany(p => p.Reviews)
                   .WithOne(r => r.Place)
                   .HasForeignKey(r => r.PlaceId);

            builder.HasMany(p => p.Favorites)
                   .WithOne(f => f.Place)
                   .HasForeignKey(f => f.PlaceId);
        }
    }
}
