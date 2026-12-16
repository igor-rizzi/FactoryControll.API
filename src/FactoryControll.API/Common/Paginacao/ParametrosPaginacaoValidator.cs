using FactoryControll.Application.Common.Paginacao;
using FluentValidation;

namespace FactoryControll.API.Common.Paginacao;

internal sealed class ParametrosPaginacaoValidator : AbstractValidator<ParametrosPaginacao>
{
    public ParametrosPaginacaoValidator()
    {
        RuleFor(p => p.Pagina).GreaterThanOrEqualTo(1);
        RuleFor(p => p.TamanhoPagina).InclusiveBetween(1, ResultadoPaginado<object>.TamanhoPaginaMaximo);
    }
}
