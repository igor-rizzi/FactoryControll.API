using FactoryControll.API.Common.Mapeamento;
using FactoryControll.Domain.Entities.Administracao;
using FactoryControll.InfraFramework.DependencyInjection;

namespace FactoryControll.API.Features.Administracao.TiposDespesa;

internal sealed class TipoDespesaMapeador : IMapeadorCrud<TipoDespesa, TipoDespesaRequest, TipoDespesaResponse>, ISingletonDependency
{
    public TipoDespesaResponse ParaResposta(TipoDespesa tipo) => new(tipo.Id, tipo.Descricao);

    public TipoDespesa Criar(TipoDespesaRequest requisicao) => new(requisicao.Descricao);

    public void Aplicar(TipoDespesaRequest requisicao, TipoDespesa tipo) => tipo.Atualizar(requisicao.Descricao);
}
