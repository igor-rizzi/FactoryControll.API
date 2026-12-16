using FactoryControll.API.Common.Mapeamento;
using FactoryControll.Domain.Entities.Administracao;
using FactoryControll.InfraFramework.DependencyInjection;

namespace FactoryControll.API.Features.Administracao.Funcoes;

internal sealed class FuncaoMapeador : IMapeadorCrud<Funcao, FuncaoRequest, FuncaoResponse>, ISingletonDependency
{
    public FuncaoResponse ParaResposta(Funcao funcao) => new(funcao.Id, funcao.Nome, funcao.Descricao);

    public Funcao Criar(FuncaoRequest requisicao) => new(requisicao.Nome, requisicao.Descricao);

    public void Aplicar(FuncaoRequest requisicao, Funcao funcao) => funcao.Atualizar(requisicao.Nome, requisicao.Descricao);
}
