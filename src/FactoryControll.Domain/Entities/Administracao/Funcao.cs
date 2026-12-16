using FactoryControll.Domain.Common;

namespace FactoryControll.Domain.Entities.Administracao;

public sealed class Funcao : Entity
{
    public const int NomeTamanhoMaximo = 100;
    public const int DescricaoTamanhoMaximo = 255;

    private Funcao() { }

    public Funcao(string nome, string descricao) => Atualizar(nome, descricao);

    public string Nome { get; private set; } = string.Empty;

    public string Descricao { get; private set; } = string.Empty;

    public void Atualizar(string nome, string descricao)
    {
        Nome = Guarda.TextoObrigatorio(nome, "Nome da função", NomeTamanhoMaximo);
        Descricao = Guarda.TextoObrigatorio(descricao, "Descrição da função", DescricaoTamanhoMaximo);
    }
}
