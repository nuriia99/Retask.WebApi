using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Retask.Domain.Entities;

namespace Retask.Infrastructure.Persistence.Configurations;

public class TaskCompletionConfiguration : IEntityTypeConfiguration<TaskCompletion>
{
    public void Configure(EntityTypeBuilder<TaskCompletion> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Notes).HasMaxLength(1000);

        builder.HasOne(c => c.TaskItem)
            .WithMany(t => t.Completions)
            .HasForeignKey(c => c.TaskItemId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
