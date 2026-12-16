using FactoryControll.API.Common.Mapeamento;
using FactoryControll.Domain.Entities.Colaboradores;
using FactoryControll.InfraFramework.DependencyInjection;

namespace FactoryControll.API.Features.Colaboradores;

internal sealed class ColaboradorMapeador(TimeProvider relogio)
    : IMapeadorCrud<Colaborador, ColaboradorRequest, ColaboradorResponse>, ISingletonDependency
{
    public ColaboradorResponse ParaResposta(Colaborador c) => new(
        c.Id, c.Cpf, c.Nome, c.Email, c.DataNascimento, c.DataAdmissao, c.DataRescisao, c.CargoId, c.FuncaoId,
        Ativo: c.EstaAtivoEm(DateOnly.FromDateTime(relogio.GetLocalNow().DateTime)));

    public Colaborador Criar(ColaboradorRequest r) =>
        new(r.Cpf, r.Nome, r.Email, r.DataNascimento, r.DataAdmissao, r.CargoId, r.FuncaoId, r.DataRescisao);

    public void Aplicar(ColaboradorRequest r, Colaborador c) =>
        c.Atualizar(r.Cpf, r.Nome, r.Email, r.DataNascimento, r.DataAdmissao, r.CargoId, r.FuncaoId, r.DataRescisao);
}
