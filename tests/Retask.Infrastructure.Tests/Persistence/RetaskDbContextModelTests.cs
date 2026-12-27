using Microsoft.EntityFrameworkCore;
using Retask.Domain.Entities;

namespace Retask.Infrastructure.Tests.Persistence;

public class RetaskDbContextModelTests
{
    [Fact]
    public void Model_ContainsAllEntities()
    {
        using var context = TestDbContextFactory.Create();

        var entityTypes = context.Model.GetEntityTypes().Select(e => e.ClrType);

        entityTypes.Should().Contain(typeof(User));
        entityTypes.Should().Contain(typeof(Project));
        entityTypes.Should().Contain(typeof(TaskItem));
        entityTypes.Should().Contain(typeof(TaskCompletion));
        entityTypes.Should().Contain(typeof(RefreshToken));
    }

    [Fact]
    public void User_Email_HasUniqueIndex()
    {
        using var context = TestDbContextFactory.Create();
        var user = context.Model.FindEntityType(typeof(User))!;

        var emailIndex = user.GetIndexes()
            .Single(i => i.Properties.Select(p => p.Name).SequenceEqual([nameof(User.Email)]));

        emailIndex.IsUnique.Should().BeTrue();
    }

    [Fact]
    public void User_Email_IsRequiredWithMaxLength()
    {
        using var context = TestDbContextFactory.Create();

        var email = context.Model.FindEntityType(typeof(User))!.FindProperty(nameof(User.Email))!;

        email.IsNullable.Should().BeFalse();
        email.GetMaxLength().Should().Be(200);
    }

    [Fact]
    public void Project_CreatedByUser_DeleteBehavior_IsRestrict()
    {
        using var context = TestDbContextFactory.Create();

        var foreignKey = context.Model.FindEntityType(typeof(Project))!
            .GetForeignKeys()
            .Single(fk => fk.PrincipalEntityType.ClrType == typeof(User));

        foreignKey.DeleteBehavior.Should().Be(DeleteBehavior.Restrict);
    }

    [Fact]
    public void TaskItem_Project_DeleteBehavior_IsCascade()
    {
        using var context = TestDbContextFactory.Create();

        var foreignKey = context.Model.FindEntityType(typeof(TaskItem))!
            .GetForeignKeys()
            .Single(fk => fk.PrincipalEntityType.ClrType == typeof(Project));

        foreignKey.DeleteBehavior.Should().Be(DeleteBehavior.Cascade);
    }

    [Fact]
    public void TaskItem_CreatedByUser_DeleteBehavior_IsRestrict()
    {
        using var context = TestDbContextFactory.Create();

        var foreignKey = context.Model.FindEntityType(typeof(TaskItem))!
            .GetForeignKeys()
            .Single(fk => fk.PrincipalEntityType.ClrType == typeof(User));

        foreignKey.DeleteBehavior.Should().Be(DeleteBehavior.Restrict);
    }

    [Fact]
    public void TaskCompletion_TaskItem_DeleteBehavior_IsCascade()
    {
        using var context = TestDbContextFactory.Create();

        var foreignKey = context.Model.FindEntityType(typeof(TaskCompletion))!
            .GetForeignKeys()
            .Single(fk => fk.PrincipalEntityType.ClrType == typeof(TaskItem));

        foreignKey.DeleteBehavior.Should().Be(DeleteBehavior.Cascade);
    }

    [Fact]
    public void RefreshToken_TokenHash_HasUniqueIndexAndMaxLength()
    {
        using var context = TestDbContextFactory.Create();
        var refreshToken = context.Model.FindEntityType(typeof(RefreshToken))!;

        var tokenHash = refreshToken.FindProperty(nameof(RefreshToken.TokenHash))!;
        tokenHash.IsNullable.Should().BeFalse();
        tokenHash.GetMaxLength().Should().Be(64);

        var index = refreshToken.GetIndexes()
            .Single(i => i.Properties.Select(p => p.Name).SequenceEqual([nameof(RefreshToken.TokenHash)]));
        index.IsUnique.Should().BeTrue();
    }

    [Fact]
    public void RefreshToken_User_DeleteBehavior_IsCascade()
    {
        using var context = TestDbContextFactory.Create();

        var foreignKey = context.Model.FindEntityType(typeof(RefreshToken))!
            .GetForeignKeys()
            .Single(fk => fk.PrincipalEntityType.ClrType == typeof(User));

        foreignKey.DeleteBehavior.Should().Be(DeleteBehavior.Cascade);
    }

    [Fact]
    public void TaskItem_Priority_IsStoredAsInt()
    {
        using var context = TestDbContextFactory.Create();

        var priority = context.Model.FindEntityType(typeof(TaskItem))!.FindProperty(nameof(TaskItem.Priority))!;

        priority.GetProviderClrType().Should().Be(typeof(int));
    }
}
