using FactoryControll.Domain.Entities.Reembolsos;
using FluentValidation;

namespace FactoryControll.API.Features.Reembolsos;

internal sealed class SolicitarReembolsoRequestValidator : AbstractValidator<SolicitarReembolsoRequest>
{
    public SolicitarReembolsoRequestValidator()
    {
        RuleFor(r => r.TipoDespesaId).GreaterThan(0);
        RuleFor(r => r.Titulo).NotEmpty().MaximumLength(Reembolso.TituloTamanhoMaximo);
        RuleFor(r => r.Descricao).NotEmpty().MaximumLength(Reembolso.DescricaoTamanhoMaximo);
        RuleFor(r => r.Valor).GreaterThan(0).PrecisionScale(18, 2, ignoreTrailingZeros: true);
        RegrasDeComprovante.Aplicar(this, r => r.ComprovanteNomeArquivo, r => r.ComprovanteContentType, r => r.ComprovanteConteudo);
    }
}
