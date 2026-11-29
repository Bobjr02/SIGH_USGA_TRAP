using FluentValidation;

namespace SIGH.Application.Users.CreateUser;

/// <summary>
/// Formato do cadastro manual de usuário. É o único lugar da regra do CPF técnico (o CreateUserService não a repete);
/// domínio de e-mail permitido, duplicidade, perfis e gerências existentes ficam no serviço (dependem de configuração
/// e do banco).
/// </summary>
public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Nome completo é obrigatório.")
            .MaximumLength(150).WithMessage("Nome completo não pode exceder 150 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("E-mail corporativo é obrigatório.")
            .EmailAddress().WithMessage("Formato de e-mail inválido.")
            .MaximumLength(150).WithMessage("E-mail não pode exceder 150 caracteres.");

        RuleFor(x => x.Cpf)
            .NotEmpty().WithMessage("CPF é obrigatório.")
            .Length(11).WithMessage("CPF deve conter exatamente 11 dígitos numéricos.")
            .Must(cpf => !SIGH.Application.Users.Bootstrap.TechnicalCpf.IsTechnical(cpf?.Trim()))
            .WithMessage("CPF inválido: esta faixa é reservada às contas técnicas do sistema.");

        RuleFor(x => x.RoleIds)
            .NotEmpty().WithMessage("Atribua ao menos um perfil (Role) para o usuário.");
    }
}
