using FactoryControll.Domain.Entities.Colaboradores;
using FactoryControll.InfraFramework.Validacao;
using FluentValidation;

namespace FactoryControll.API.Features.Colaboradores;

internal sealed class ColaboradorRequestValidator : AbstractValidator<ColaboradorRequest>
{
    public ColaboradorRequestValidator(TimeProvider relogio)
    {
        RuleFor(r => r.Cpf).NotEmpty().Must(Cpf.EhValido).WithMessage("CPF inválido.");

        RuleFor(r => r.Nome)
            .NotEmpty()
            .MaximumLength(Colaborador.NomeTamanhoMaximo)
            .Must(nome => nome?.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length >= 2)
            .WithMessage("Informe o nome completo (nome e sobrenome).");

        RuleFor(r => r.Email).NotEmpty().EmailAddress().MaximumLength(Colaborador.EmailTamanhoMaximo);

        RuleFor(r => r.DataNascimento)
            .Must(data => data < DateOnly.FromDateTime(relogio.GetLocalNow().DateTime))
            .WithMessage("A data de nascimento deve estar no passado.");

        RuleFor(r => r.DataAdmissao).GreaterThan(r => r.DataNascimento)
            .WithMessage("A data de admissão deve ser posterior à data de nascimento.");

        RuleFor(r => r.DataRescisao).GreaterThanOrEqualTo(r => r.DataAdmissao)
            .When(r => r.DataRescisao is not null)
            .WithMessage("A data de rescisão não pode ser anterior à data de admissão.");

        RuleFor(r => r.CargoId).GreaterThan(0);
        RuleFor(r => r.FuncaoId).GreaterThan(0);
    }
}
