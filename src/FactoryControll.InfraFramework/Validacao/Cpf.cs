namespace FactoryControll.InfraFramework.Validacao;

public static class Cpf
{
    /// <summary>Valida o CPF pelos dígitos verificadores. Aceita valores com ou sem máscara.</summary>
    public static bool EhValido(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            return false;

        var digitos = valor.Where(char.IsAsciiDigit).Select(c => c - '0').ToArray();

        if (digitos.Length != 11 || digitos.All(d => d == digitos[0]))
            return false;

        return digitos[9] == CalcularDigito(digitos, 9) && digitos[10] == CalcularDigito(digitos, 10);
    }

    private static int CalcularDigito(int[] digitos, int quantidade)
    {
        var soma = 0;
        for (var i = 0; i < quantidade; i++)
            soma += digitos[i] * (quantidade + 1 - i);

        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}
