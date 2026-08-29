using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Persistence.Configurations;

public class ProjectLabelConfiguration : IEntityTypeConfiguration<ProjectLabel>
{
    public void Configure(EntityTypeBuilder<ProjectLabel> builder)
    {
        builder.ToTable("project_label");
        builder.HasKey(pl => new { pl.ProjectId, pl.LabelId });

        builder.HasOne(pl => pl.Project)
            .WithMany(p => p.ProjectLabels)
            .HasForeignKey(pl => pl.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(pl => pl.Label)
            .WithMany(l => l.ProjectLabels)
            .HasForeignKey(pl => pl.LabelId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
