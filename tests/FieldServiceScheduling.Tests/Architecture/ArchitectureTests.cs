using FieldServiceScheduling.Application.Commands.AssignTechnician;
using FieldServiceScheduling.Domain.Aggregates;
using NetArchTest.Rules;

namespace FieldServiceScheduling.Tests.Architecture;

public sealed class ArchitectureTests
{
    private const string ApplicationNamespace = "FieldServiceScheduling.Application";
    private const string InfrastructureNamespace = "FieldServiceScheduling.Infrastructure";
    private const string ApiNamespace = "FieldServiceScheduling.API";

    [Fact]
    public void Domain_MustNotDependOnApplication()
    {
        var result = Types.InAssembly(typeof(JobAssignment).Assembly)
            .ShouldNot()
            .HaveDependencyOn(ApplicationNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Domain depends on Application: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Domain_MustNotDependOnInfrastructure()
    {
        var result = Types.InAssembly(typeof(JobAssignment).Assembly)
            .ShouldNot()
            .HaveDependencyOn(InfrastructureNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Domain depends on Infrastructure: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Application_MustNotDependOnInfrastructure()
    {
        var result = Types.InAssembly(typeof(AssignTechnicianCommand).Assembly)
            .ShouldNot()
            .HaveDependencyOn(InfrastructureNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Application depends on Infrastructure: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Application_MustNotDependOnApi()
    {
        var result = Types.InAssembly(typeof(AssignTechnicianCommand).Assembly)
            .ShouldNot()
            .HaveDependencyOn(ApiNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Application depends on API: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Domain_MustNotDependOnEfCore()
    {
        var result = Types.InAssembly(typeof(JobAssignment).Assembly)
            .ShouldNot()
            .HaveDependencyOn("Microsoft.EntityFrameworkCore")
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Domain depends on EF Core: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Domain_MustNotDependOnMediatR()
    {
        var result = Types.InAssembly(typeof(JobAssignment).Assembly)
            .ShouldNot()
            .HaveDependencyOn("MediatR")
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Domain depends on MediatR: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
