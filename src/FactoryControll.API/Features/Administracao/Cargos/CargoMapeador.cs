using FactoryControll.API.Common.Mapeamento;
using FactoryControll.Domain.Entities.Administracao;
using FactoryControll.InfraFramework.DependencyInjection;

namespace FactoryControll.API.Features.Administracao.Cargos;

internal sealed class CargoMapeador : IMapeadorCrud<Cargo, CargoRequest, CargoResponse>, ISingletonDependency
{
    public CargoResponse ParaResposta(Cargo cargo) => new(cargo.Id, cargo.Nome, cargo.Descricao);

    public Cargo Criar(CargoRequest requisicao) => new(requisicao.Nome, requisicao.Descricao);

    public void Aplicar(CargoRequest requisicao, Cargo cargo) => cargo.Atualizar(requisicao.Nome, requisicao.Descricao);
}
