using FactoryControll.Domain.Common;

namespace FactoryControll.Domain.Entities.Administracao;

public sealed class TipoDespesa : Entity
{
    public const int DescricaoTamanhoMaximo = 100;

    private TipoDespesa() { }

    public TipoDespesa(string descricao) => Atualizar(descricao);

    public string Descricao { get; private set; } = string.Empty;

    public void Atualizar(string descricao) =>
        Descricao = Guarda.TextoObrigatorio(descricao, "Descrição do tipo de despesa", DescricaoTamanhoMaximo);
}
