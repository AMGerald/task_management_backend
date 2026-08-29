using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Persistence.Configurations;

public class MultiTableConfiguration : IEntityTypeConfiguration<MultiTable>
{
    public void Configure(EntityTypeBuilder<MultiTable> builder)
    {
        builder.ToTable("multi_table");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Name).HasMaxLength(100).IsRequired();
        builder.Property(m => m.Key).HasMaxLength(180).IsRequired();
        builder.Property(m => m.Value).HasMaxLength(200).IsRequired();

        builder.HasOne(m => m.Parent)
            .WithMany(m => m.Children)
            .HasForeignKey(m => m.ParentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}