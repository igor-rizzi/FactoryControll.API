using FactoryControll.Domain.Entities.Administracao;
using FluentValidation;

namespace FactoryControll.API.Features.Administracao.Cargos;

internal sealed class CargoRequestValidator : AbstractValidator<CargoRequest>
{
    public CargoRequestValidator()
    {
        RuleFor(r => r.Nome).NotEmpty().MaximumLength(Cargo.NomeTamanhoMaximo);
        RuleFor(r => r.Descricao).NotEmpty().MaximumLength(Cargo.DescricaoTamanhoMaximo);
    }
}
