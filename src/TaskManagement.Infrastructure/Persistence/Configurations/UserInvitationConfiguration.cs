using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Persistence.Configurations;

public class UserInvitationConfiguration : IEntityTypeConfiguration<UserInvitation>
{
    public void Configure(EntityTypeBuilder<UserInvitation> builder)
    {
        builder.ToTable("user_invitation");
        builder.HasKey(ui => ui.Id);

        builder.Property(ui => ui.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(ui => ui.CreatedAt).IsRequired();

        builder.HasOne(ui => ui.Project)
            .WithMany()
            .HasForeignKey(ui => ui.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ui => ui.UserInvitated)
            .WithMany()
            .HasForeignKey(ui => ui.UserInvitatedId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ui => ui.UserCreated)
            .WithMany()
            .HasForeignKey(ui => ui.UserCreatedId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
