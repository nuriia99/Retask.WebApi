using Microsoft.EntityFrameworkCore;
using Retask.Domain.Entities;
using Retask.Infrastructure.Persistence;

namespace Retask.Infrastructure.Tests.Persistence;

public class RetaskDbContextModelTests
{
    private static RetaskDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<RetaskDbContext>()
            .UseNpgsql("Host=localhost;Database=retask_tests")
            .Options;

        return new RetaskDbContext(options);
    }

    [Fact]
    public void Model_ContainsAllEntities()
    {
        using var context = CreateContext();

        var entityTypes = context.Model.GetEntityTypes().Select(e => e.ClrType);

        entityTypes.Should().Contain(typeof(User));
        entityTypes.Should().Contain(typeof(Project));
        entityTypes.Should().Contain(typeof(TaskItem));
        entityTypes.Should().Contain(typeof(TaskCompletion));
    }

    [Fact]
    public void User_Email_HasUniqueIndex()
    {
        using var context = CreateContext();
        var user = context.Model.FindEntityType(typeof(User))!;

        var emailIndex = user.GetIndexes()
            .Single(i => i.Properties.Select(p => p.Name).SequenceEqual([nameof(User.Email)]));

        emailIndex.IsUnique.Should().BeTrue();
    }

    [Fact]
    public void User_Email_IsRequiredWithMaxLength()
    {
        using var context = CreateContext();

        var email = context.Model.FindEntityType(typeof(User))!.FindProperty(nameof(User.Email))!;

        email.IsNullable.Should().BeFalse();
        email.GetMaxLength().Should().Be(200);
    }

    [Fact]
    public void Project_CreatedByUser_DeleteBehavior_IsRestrict()
    {
        using var context = CreateContext();

        var foreignKey = context.Model.FindEntityType(typeof(Project))!
            .GetForeignKeys()
            .Single(fk => fk.PrincipalEntityType.ClrType == typeof(User));

        foreignKey.DeleteBehavior.Should().Be(DeleteBehavior.Restrict);
    }

    [Fact]
    public void TaskItem_Project_DeleteBehavior_IsCascade()
    {
        using var context = CreateContext();

        var foreignKey = context.Model.FindEntityType(typeof(TaskItem))!
            .GetForeignKeys()
            .Single(fk => fk.PrincipalEntityType.ClrType == typeof(Project));

        foreignKey.DeleteBehavior.Should().Be(DeleteBehavior.Cascade);
    }

    [Fact]
    public void TaskItem_CreatedByUser_DeleteBehavior_IsRestrict()
    {
        using var context = CreateContext();

        var foreignKey = context.Model.FindEntityType(typeof(TaskItem))!
            .GetForeignKeys()
            .Single(fk => fk.PrincipalEntityType.ClrType == typeof(User));

        foreignKey.DeleteBehavior.Should().Be(DeleteBehavior.Restrict);
    }

    [Fact]
    public void TaskCompletion_TaskItem_DeleteBehavior_IsCascade()
    {
        using var context = CreateContext();

        var foreignKey = context.Model.FindEntityType(typeof(TaskCompletion))!
            .GetForeignKeys()
            .Single(fk => fk.PrincipalEntityType.ClrType == typeof(TaskItem));

        foreignKey.DeleteBehavior.Should().Be(DeleteBehavior.Cascade);
    }

    [Fact]
    public void TaskItem_Priority_IsStoredAsInt()
    {
        using var context = CreateContext();

        var priority = context.Model.FindEntityType(typeof(TaskItem))!.FindProperty(nameof(TaskItem.Priority))!;

        priority.GetProviderClrType().Should().Be(typeof(int));
    }
}
