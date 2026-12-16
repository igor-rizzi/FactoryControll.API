using FactoryControll.Domain.Entities.Administracao;
using FluentValidation;

namespace FactoryControll.API.Features.Administracao.TiposDespesa;

internal sealed class TipoDespesaRequestValidator : AbstractValidator<TipoDespesaRequest>
{
    public TipoDespesaRequestValidator() =>
        RuleFor(r => r.Descricao).NotEmpty().MaximumLength(TipoDespesa.DescricaoTamanhoMaximo);
}
