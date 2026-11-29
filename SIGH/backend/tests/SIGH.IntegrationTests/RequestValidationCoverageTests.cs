using FluentAssertions;
using FluentValidation;
using FluentValidation.Validators;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using SIGH.Application.Validators;
using Xunit;

namespace SIGH.IntegrationTests;

/// <summary>
/// Proteção: todo AbstractValidator do backend tem de ser executado por algum endpoint. Falha se surgir um validador
/// que nenhum endpoint executa (o caso dos 18 que existiam sem rodar até o PR do RequestValidation).
/// Para cada validador: o tipo validado tem IValidator registrado; existe uma interface de serviço com método que
/// recebe esse tipo, decorada pelo RequestValidation (o objeto resolvido é um ValidatingProxy); e algum controller da
/// API recebe essa interface no construtor.
/// </summary>
public class RequestValidationCoverageTests : IntegrationTestBase
{
    public RequestValidationCoverageTests(CustomWebApplicationFactory factory) : base(factory) { }

    /// <summary>Validadores concretos dos projetos do backend (Application, Api, Infrastructure, Persistence, Demo).</summary>
    public static IReadOnlyList<Type> AllValidators() =>
        new[] { typeof(SIGH.Application.DependencyInjection).Assembly, typeof(SIGH.Api.Controllers.BaseController).Assembly,
                typeof(SIGH.Persistence.DependencyInjection).Assembly, typeof(SIGH.Infrastructure.DependencyInjection).Assembly,
                typeof(SIGH.Demo.DemoDataOptions).Assembly, typeof(SIGH.Domain.Entities.User).Assembly }
            .Distinct()
            .SelectMany(a => a.GetTypes())
            .Where(t => t is { IsClass: true, IsAbstract: false } && ValidatedType(t) is not null)
            .OrderBy(t => t.FullName)
            .ToList();

    private static Type? ValidatedType(Type validator)
    {
        for (var type = validator.BaseType; type is not null; type = type.BaseType)
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(AbstractValidator<>))
                return type.GetGenericArguments()[0];
        return null;
    }

    private static readonly IReadOnlyList<Type> ControllerDependencies = typeof(SIGH.Api.Controllers.BaseController).Assembly.GetTypes()
        .Where(t => !t.IsAbstract && typeof(ControllerBase).IsAssignableFrom(t))
        .SelectMany(t => t.GetConstructors().SelectMany(c => c.GetParameters()).Select(p => p.ParameterType))
        .Distinct()
        .ToList();

    [Fact]
    public void ThereAreValidators_ToCheck()
    {
        AllValidators().Should().NotBeEmpty();
    }

    [Fact]
    public async Task EveryValidator_IsExecutedBeforeTheServiceOfAnEndpoint()
    {
        _ = Factory.CreateClient();
        await using var scope = Factory.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var problems = new List<string>();

        foreach (var validator in AllValidators())
        {
            var validated = ValidatedType(validator)!;
            if (services.GetService(typeof(IValidator<>).MakeGenericType(validated)) is null)
            {
                problems.Add($"{validator.Name}: IValidator<{validated.Name}> não está registrado.");
                continue;
            }

            var endpointServices = ControllerDependencies
                .Where(i => i.IsInterface && RequestValidation.MethodsOf(i).Any(m => m.GetParameters().Any(p => p.ParameterType == validated)))
                .ToList();
            if (endpointServices.Count == 0)
            {
                problems.Add($"{validator.Name}: nenhum controller usa um serviço que recebe {validated.Name} (validador sem endpoint: remova ou ligue a um).");
                continue;
            }

            foreach (var service in endpointServices)
                if (services.GetService(service) is not ValidatingProxy)
                    problems.Add($"{validator.Name}: {service.Name} não passa pelo RequestValidation (o validador não roda).");
        }

        problems.Should().BeEmpty();
    }

    [Fact]
    public void NoValidator_HasAsyncRules()
    {
        // O RequestValidation valida de forma síncrona: uma regra assíncrona (MustAsync…) quebraria em tempo de execução.
        _ = Factory.CreateClient();
        using var scope = Factory.Services.CreateScope();
        foreach (var validator in AllValidators())
        {
            var instance = (IValidator)scope.ServiceProvider.GetRequiredService(typeof(IValidator<>).MakeGenericType(ValidatedType(validator)!));
            var descriptor = instance.CreateDescriptor();
            descriptor.Rules.SelectMany(r => r.Components).Should().NotContain(c => c.HasAsyncCondition || c.Validator.GetType().GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IAsyncPropertyValidator<,>)),
                $"{validator.Name} não pode ter regra assíncrona");
        }
    }
}
