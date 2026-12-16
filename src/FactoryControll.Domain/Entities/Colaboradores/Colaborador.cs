using FactoryControll.Domain.Common;
using FactoryControll.Domain.Entities.Administracao;

namespace FactoryControll.Domain.Entities.Colaboradores;

public sealed class Colaborador : Entity
{
    public const int CpfTamanho = 11;
    public const int NomeTamanhoMaximo = 200;
    public const int EmailTamanhoMaximo = 150;

    private Colaborador() { }

    public Colaborador(string cpf, string nome, string email, DateOnly dataNascimento, DateOnly dataAdmissao,
        long cargoId, long funcaoId, DateOnly? dataRescisao = null) =>
        Atualizar(cpf, nome, email, dataNascimento, dataAdmissao, cargoId, funcaoId, dataRescisao);

    public string Cpf { get; private set; } = string.Empty;

    public string Nome { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public DateOnly DataNascimento { get; private set; }

    public DateOnly DataAdmissao { get; private set; }

    public DateOnly? DataRescisao { get; private set; }

    public long CargoId { get; private set; }

    public long FuncaoId { get; private set; }

    public Cargo? Cargo { get; private set; }

    public Funcao? Funcao { get; private set; }

    public void Atualizar(string cpf, string nome, string email, DateOnly dataNascimento, DateOnly dataAdmissao,
        long cargoId, long funcaoId, DateOnly? dataRescisao)
    {
        if (dataRescisao.HasValue && dataRescisao.Value < dataAdmissao)
            throw new RegraDeNegocioException("A data de rescisão não pode ser anterior à data de admissão.");

        Cpf = NormalizarCpf(cpf);
        Nome = Guarda.TextoObrigatorio(nome, "Nome", NomeTamanhoMaximo);
        Email = Guarda.Email(email, "E-mail", EmailTamanhoMaximo);
        DataNascimento = dataNascimento;
        DataAdmissao = dataAdmissao;
        DataRescisao = dataRescisao;
        CargoId = Guarda.IdentificadorValido(cargoId, "Cargo");
        FuncaoId = Guarda.IdentificadorValido(funcaoId, "Função");
    }

    /// <summary>O colaborador deixa de estar ativo a partir do dia da rescisão.</summary>
    public bool EstaAtivoEm(DateOnly data) => DataRescisao is null || data < DataRescisao.Value;

    private static string NormalizarCpf(string? cpf)
    {
        var digitos = new string((cpf ?? string.Empty).Where(char.IsAsciiDigit).ToArray());

        if (digitos.Length != CpfTamanho)
            throw new RegraDeNegocioException("O CPF deve conter 11 dígitos.");

        return digitos;
    }
}
