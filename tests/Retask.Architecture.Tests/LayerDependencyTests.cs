using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Retask.Architecture.Tests;

public class LayerDependencyTests
{
    private const string PresentationProject = "1. Retask.WebApi/Retask.WebApi.csproj";
    private const string ApplicationProject = "2. Retask.Application/Retask.Application.csproj";
    private const string DomainProject = "3. Retask.Domain/Retask.Domain.csproj";
    private const string InfrastructureProject = "4. Retask.Infrastructure/Retask.Infrastructure.csproj";
    private const string XCuttingProject = "5. Retask.XCutting/Retask.XCutting.csproj";
    private const string WebProject = "7. Retask.Web/Retask.Web.csproj";

    private static readonly string[] LayerFolders =
    [
        "1. Retask.WebApi",
        "2. Retask.Application",
        "3. Retask.Domain",
        "4. Retask.Infrastructure",
        "5. Retask.XCutting",
        "7. Retask.Web"
    ];

    private static readonly Regex TypeDeclarationPattern = new(
        @"^\s*(?:public|private|protected|internal)?\s*(?:static|sealed|abstract|partial|readonly|file)?\s*(?:class|interface|struct|record(?:\s+(?:class|struct))?|enum)\s+[A-Za-z_]\w*",
        RegexOptions.Multiline | RegexOptions.Compiled);

    private static readonly string RepoRoot = FindRepoRoot();

    [Fact]
    public void SourceFiles_DeclareAtMostOneType()
    {
        var offendingFiles = Directory.EnumerateFiles(RepoRoot, "*.cs", SearchOption.AllDirectories)
            .Where(file => !IsBuildOutput(file))
            .Where(file => TypeDeclarationPattern.Matches(File.ReadAllText(file)).Count > 1)
            .Select(file => Path.GetRelativePath(RepoRoot, file).Replace('\\', '/'))
            .ToArray();

        offendingFiles.Should().BeEmpty();
    }

    [Fact]
    public void Domain_HasNoProjectOrPackageDependencies()
    {
        var project = LoadProject(DomainProject);

        ProjectReferences(project).Should().BeEmpty();
        PackageReferences(project).Should().BeEmpty();
    }

    [Fact]
    public void Domain_DoesNotUseOuterLayerOrInfrastructureNamespaces()
    {
        var forbidden = new[]
        {
            "using Retask.Application",
            "using Retask.Infrastructure",
            "using Retask.WebApi",
            "using Retask.XCutting",
            "using Microsoft.EntityFrameworkCore",
            "using Microsoft.AspNetCore"
        };

        var offendingFiles = FindFilesContaining("3. Retask.Domain", forbidden);

        offendingFiles.Should().BeEmpty();
    }

    [Fact]
    public void Application_ReferencesOnlyDomainAndXCutting()
    {
        var project = LoadProject(ApplicationProject);
        var references = ProjectReferences(project);

        references.Should().HaveCount(2);
        references.Should().Contain(path => path.EndsWith("Retask.Domain.csproj"));
        references.Should().Contain(path => path.EndsWith("Retask.XCutting.csproj"));
        FrameworkReferences(project).Should().BeEmpty();
        PackageReferences(project).Should().NotContain("Microsoft.EntityFrameworkCore");
        PackageReferences(project).Should().NotContain("Microsoft.AspNetCore.Http");
        PackageReferences(project).Should().NotContain("Microsoft.AspNetCore.Http.Abstractions");
        PackageReferences(project).Should().NotContain("System.IdentityModel.Tokens.Jwt");
        PackageReferences(project).Should().NotContain("Microsoft.IdentityModel.Tokens");
        PackageReferences(project).Should().NotContain("BCrypt.Net-Next");
    }

    [Fact]
    public void Application_DoesNotUseInfrastructureOrPresentationNamespaces()
    {
        var forbidden = new[]
        {
            "using Retask.Infrastructure",
            "using Retask.WebApi",
            "using Microsoft.EntityFrameworkCore",
            "using Microsoft.AspNetCore"
        };

        var offendingFiles = FindFilesContaining("2. Retask.Application", forbidden);

        offendingFiles.Should().BeEmpty();
    }

    [Fact]
    public void Infrastructure_ReferencesOnlyDomainAndApplication()
    {
        var project = LoadProject(InfrastructureProject);
        var references = ProjectReferences(project);

        references.Should().HaveCount(2);
        references.Should().Contain(path => path.EndsWith("Retask.Domain.csproj"));
        references.Should().Contain(path => path.EndsWith("Retask.Application.csproj"));
        PackageReferences(project).Should().NotContain("Microsoft.AspNetCore.Authentication.JwtBearer");
    }

    [Fact]
    public void Infrastructure_DoesNotUseApplicationServicesDtosOrPresentation()
    {
        var forbidden = new[]
        {
            "using Retask.Application.Services",
            "using Retask.Application.DTOs",
            "using Retask.WebApi"
        };

        var offendingFiles = FindFilesContaining("4. Retask.Infrastructure", forbidden);

        offendingFiles.Should().BeEmpty();
    }

    [Fact]
    public void XCutting_HasNoProjectOrPackageDependencies()
    {
        var project = LoadProject(XCuttingProject);

        ProjectReferences(project).Should().BeEmpty();
        PackageReferences(project).Should().BeEmpty();
    }

    [Fact]
    public void XCutting_DoesNotUseOtherLayerNamespaces()
    {
        var forbidden = new[]
        {
            "using Retask.Application",
            "using Retask.Infrastructure",
            "using Retask.WebApi",
            "using Retask.Domain"
        };

        var offendingFiles = FindFilesContaining("5. Retask.XCutting", forbidden);

        offendingFiles.Should().BeEmpty();
    }

    [Fact]
    public void Presentation_ReferencesApplicationAndInfrastructure()
    {
        var project = LoadProject(PresentationProject);
        var references = ProjectReferences(project);

        references.Should().Contain(path => path.EndsWith("Retask.Application.csproj"));
        references.Should().Contain(path => path.EndsWith("Retask.Infrastructure.csproj"));
    }

    [Fact]
    public void Controllers_DoNotUseInfrastructureOrEntityFramework()
    {
        var controllersFolder = Path.Combine(RepoRoot, "1. Retask.WebApi", "Controllers");
        var forbidden = new[]
        {
            "using Retask.Infrastructure",
            "using Microsoft.EntityFrameworkCore"
        };

        var offendingFiles = Directory.EnumerateFiles(controllersFolder, "*.cs", SearchOption.AllDirectories)
            .Where(file => ContainsAny(file, forbidden))
            .Select(file => Path.GetRelativePath(RepoRoot, file))
            .ToArray();

        offendingFiles.Should().BeEmpty();
    }

    [Fact]
    public void Web_DoesNotReferenceBackendLayersOrEntityFramework()
    {
        var project = LoadProject(WebProject);

        ProjectReferences(project).Should().BeEmpty();
        PackageReferences(project).Should().NotContain("Microsoft.EntityFrameworkCore");
        PackageReferences(project).Should().NotContain("Npgsql.EntityFrameworkCore.PostgreSQL");
    }

    [Fact]
    public void RepositoryInterfaces_LiveInDomainRepositories()
    {
        var pattern = new Regex(@"\binterface\s+I\w*Repository\b", RegexOptions.Compiled);
        var declarations = LayerFolders
            .SelectMany(folder => SourceFiles(folder))
            .Where(file => pattern.IsMatch(file.Content))
            .Select(file => file.RelativePath)
            .ToArray();

        declarations.Should().NotBeEmpty();
        declarations.Should().OnlyContain(path => path.StartsWith("3. Retask.Domain/Repositories/", StringComparison.Ordinal));
    }

    private static string FindRepoRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Retask.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName
            ?? throw new InvalidOperationException("Repository root with Retask.slnx was not found.");
    }

    private static XDocument LoadProject(string relativePath)
    {
        return XDocument.Load(Path.Combine(RepoRoot, relativePath));
    }

    private static string[] ProjectReferences(XDocument project)
    {
        return project.Descendants("ProjectReference")
            .Select(element => (string)element.Attribute("Include")!)
            .ToArray();
    }

    private static string[] PackageReferences(XDocument project)
    {
        return project.Descendants("PackageReference")
            .Select(element => (string)element.Attribute("Include")!)
            .ToArray();
    }

    private static string[] FrameworkReferences(XDocument project)
    {
        return project.Descendants("FrameworkReference")
            .Select(element => (string)element.Attribute("Include")!)
            .ToArray();
    }

    private static IEnumerable<(string RelativePath, string Content)> SourceFiles(string relativeFolder)
    {
        var root = Path.Combine(RepoRoot, relativeFolder);

        return Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
            .Where(file => !IsBuildOutput(file))
            .Select(file => (
                RelativePath: Path.GetRelativePath(RepoRoot, file).Replace('\\', '/'),
                Content: File.ReadAllText(file)));
    }

    private static string[] FindFilesContaining(string relativeFolder, IEnumerable<string> forbiddenSnippets)
    {
        var snippets = forbiddenSnippets.ToArray();

        return SourceFiles(relativeFolder)
            .Where(file => snippets.Any(snippet => file.Content.Contains(snippet, StringComparison.Ordinal)))
            .Select(file => file.RelativePath)
            .ToArray();
    }

    private static bool ContainsAny(string file, IEnumerable<string> snippets)
    {
        var content = File.ReadAllText(file);
        return snippets.Any(snippet => content.Contains(snippet, StringComparison.Ordinal));
    }

    private static bool IsBuildOutput(string path)
    {
        var parts = path.Split(Path.DirectorySeparatorChar);
        return parts.Contains("bin") || parts.Contains("obj");
    }
}
