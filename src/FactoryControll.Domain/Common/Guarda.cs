namespace FactoryControll.Domain.Common;

/// <summary>Validações de invariantes reutilizadas pelas entidades. Lança <see cref="RegraDeNegocioException"/>.</summary>
internal static class Guarda
{
    public static string TextoObrigatorio(string? valor, string campo, int tamanhoMaximo)
    {
        var texto = valor?.Trim();

        if (string.IsNullOrEmpty(texto))
            throw new RegraDeNegocioException($"{campo} é obrigatório.");

        if (texto.Length > tamanhoMaximo)
            throw new RegraDeNegocioException($"{campo} deve ter no máximo {tamanhoMaximo} caracteres.");

        return texto;
    }

    public static string Email(string? valor, string campo, int tamanhoMaximo)
    {
        var email = TextoObrigatorio(valor, campo, tamanhoMaximo).ToLowerInvariant();

        var arroba = email.IndexOf('@', StringComparison.Ordinal);
        if (arroba <= 0 || arroba == email.Length - 1)
            throw new RegraDeNegocioException($"{campo} inválido.");

        return email;
    }

    public static long IdentificadorValido(long id, string campo)
    {
        if (id <= 0)
            throw new RegraDeNegocioException($"{campo} é obrigatório.");

        return id;
    }

    public static TEnum EnumDefinido<TEnum>(TEnum valor, string campo) where TEnum : struct, Enum
    {
        if (!Enum.IsDefined(valor))
            throw new RegraDeNegocioException($"{campo} inválido.");

        return valor;
    }
}
