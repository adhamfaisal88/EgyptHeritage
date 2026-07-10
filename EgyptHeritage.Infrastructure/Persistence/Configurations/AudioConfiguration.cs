using EgyptHeritage.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Infrastructure.Persistence.Configurations
{
    public class AudioConfiguration : IEntityTypeConfiguration<Audio>
    {
        public void Configure(EntityTypeBuilder<Audio> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.AudioUrlAr).HasMaxLength(500);
            builder.Property(a => a.AudioUrlEn).HasMaxLength(500);
            builder.Property(a => a.ScriptAr).HasColumnType("nvarchar(max)");
            builder.Property(a => a.ScriptEn).HasColumnType("nvarchar(max)");
        }
    }
}
