using FactoryControll.Domain.Entities.Reembolsos;
using FluentValidation;

namespace FactoryControll.API.Features.Reembolsos;

internal static class RegrasDeComprovante
{
    public const int TamanhoMaximoEmBytes = 5 * 1024 * 1024;

    public static readonly string[] TiposPermitidos = ["application/pdf", "image/png", "image/jpeg"];

    public static void Aplicar<T>(
        AbstractValidator<T> validador,
        System.Linq.Expressions.Expression<Func<T, string?>> nome,
        System.Linq.Expressions.Expression<Func<T, string?>> contentType,
        System.Linq.Expressions.Expression<Func<T, byte[]?>> conteudo)
    {
        validador.RuleFor(nome).NotEmpty().MaximumLength(Reembolso.ComprovanteNomeArquivoTamanhoMaximo);

        validador.RuleFor(contentType).NotEmpty()
            .Must(tipo => TiposPermitidos.Contains(tipo, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Tipo de arquivo não permitido. Envie PDF, PNG ou JPEG.");

        validador.RuleFor(conteudo).NotEmpty()
            .Must(bytes => bytes is null || bytes.Length <= TamanhoMaximoEmBytes)
            .WithMessage("O comprovante deve ter no máximo 5 MB.");
    }
}
