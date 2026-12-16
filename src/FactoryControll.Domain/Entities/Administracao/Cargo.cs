using FactoryControll.Domain.Common;

namespace FactoryControll.Domain.Entities.Administracao;

public sealed class Cargo : Entity
{
    public const int NomeTamanhoMaximo = 100;
    public const int DescricaoTamanhoMaximo = 255;

    // Construtor usado pelo EF Core para materializar a entidade.
    private Cargo() { }

    public Cargo(string nome, string descricao) => Atualizar(nome, descricao);

    public string Nome { get; private set; } = string.Empty;

    public string Descricao { get; private set; } = string.Empty;

    public void Atualizar(string nome, string descricao)
    {
        Nome = Guarda.TextoObrigatorio(nome, "Nome do cargo", NomeTamanhoMaximo);
        Descricao = Guarda.TextoObrigatorio(descricao, "Descrição do cargo", DescricaoTamanhoMaximo);
    }
}
