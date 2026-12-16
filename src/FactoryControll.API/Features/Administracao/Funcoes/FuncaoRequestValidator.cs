using FactoryControll.Domain.Entities.Administracao;
using FluentValidation;

namespace FactoryControll.API.Features.Administracao.Funcoes;

internal sealed class FuncaoRequestValidator : AbstractValidator<FuncaoRequest>
{
    public FuncaoRequestValidator()
    {
        RuleFor(r => r.Nome).NotEmpty().MaximumLength(Funcao.NomeTamanhoMaximo);
        RuleFor(r => r.Descricao).NotEmpty().MaximumLength(Funcao.DescricaoTamanhoMaximo);
    }
}
