using System.Reflection;
using System.Runtime.ExceptionServices;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace SIGH.Application.Validators;

/// <summary>
/// Execução única dos validadores (FluentValidation) dos requests da API. Todo serviço registrado por interface cujo
/// método recebe um tipo que tem <see cref="IValidator{T}"/> é decorado: antes de chamar o serviço, o request é
/// validado e, se inválido, sai uma <see cref="ValidationException"/>, que o GlobalExceptionMiddleware devolve como 400
/// com as mensagens em português. A validação acontece na fronteira do serviço (e não num filtro do MVC) porque vários
/// controllers montam o request da aplicação dentro da ação, com o id da rota e o usuário do token.
/// Regra única: o validador só tem o formato do request que nenhum outro lugar confere; invariantes de entidade ficam no
/// domínio e regras que dependem de configuração ou do banco ficam no serviço.
/// </summary>
public static class RequestValidation
{
    /// <summary>Decora os serviços já registrados. Chame depois de registrar os serviços e os validadores.</summary>
    public static IServiceCollection AddRequestValidation(this IServiceCollection services)
    {
        var validated = ValidatedTypes(services);
        for (var i = 0; i < services.Count; i++)
        {
            var descriptor = services[i];
            if (descriptor.IsKeyedService || !ShouldDecorate(descriptor.ServiceType, validated))
                continue;
            services[i] = Decorate(descriptor);
        }
        return services;
    }

    /// <summary>Tipos de request com validador registrado (IValidator&lt;T&gt;).</summary>
    public static HashSet<Type> ValidatedTypes(IServiceCollection services) =>
        services.Where(d => !d.IsKeyedService && d.ServiceType.IsGenericType && d.ServiceType.GetGenericTypeDefinition() == typeof(IValidator<>))
            .Select(d => d.ServiceType.GetGenericArguments()[0])
            .ToHashSet();

    /// <summary>Interface de serviço com algum método que recebe um tipo validado.</summary>
    public static bool ShouldDecorate(Type serviceType, IReadOnlySet<Type> validated) =>
        serviceType.IsInterface && !serviceType.IsGenericTypeDefinition && serviceType != typeof(IValidator)
        && !(serviceType.IsGenericType && serviceType.GetGenericTypeDefinition() == typeof(IValidator<>))
        && MethodsOf(serviceType).Any(m => m.GetParameters().Any(p => validated.Contains(p.ParameterType)));

    public static IEnumerable<MethodInfo> MethodsOf(Type serviceType) =>
        serviceType.GetMethods().Concat(serviceType.GetInterfaces().SelectMany(i => i.GetMethods()));

    private static ServiceDescriptor Decorate(ServiceDescriptor descriptor)
    {
        Func<IServiceProvider, object> inner = descriptor.ImplementationFactory
            ?? (descriptor.ImplementationInstance is { } instance
                ? _ => instance
                : sp => ActivatorUtilities.CreateInstance(sp, descriptor.ImplementationType!));
        return ServiceDescriptor.Describe(descriptor.ServiceType,
            sp => ValidatingProxy.Create(descriptor.ServiceType, inner(sp), sp), descriptor.Lifetime);
    }
}

/// <summary>Proxy que valida os argumentos com validador e depois chama o serviço real.</summary>
public class ValidatingProxy : DispatchProxy
{
    private object _target = null!;
    private IServiceProvider _services = null!;

    /// <summary>O serviço real (para os testes conferirem que o proxy está no caminho).</summary>
    public object Target => _target;

    public static object Create(Type serviceType, object target, IServiceProvider services)
    {
        var proxy = (ValidatingProxy)DispatchProxy.Create(serviceType, typeof(ValidatingProxy));
        proxy._target = target;
        proxy._services = services;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        ArgumentNullException.ThrowIfNull(targetMethod);
        var parameters = targetMethod.GetParameters();
        for (var i = 0; i < parameters.Length && args is not null; i++)
        {
            if (args[i] is not { } argument)
                continue;
            var validatorType = typeof(IValidator<>).MakeGenericType(parameters[i].ParameterType);
            if (_services.GetService(validatorType) is not IValidator validator)
                continue;
            var result = validator.Validate(new ValidationContext<object>(argument));
            if (!result.IsValid)
                throw new ValidationException(result.Errors);
        }

        try
        {
            return targetMethod.Invoke(_target, args);
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
            throw;
        }
    }
}
