using FactoryControll.Application.Common.Models;
using FactoryControll.Application.Reembolsos.Interfaces;
using FactoryControll.Application.Reembolsos.Models;
using FactoryControll.Domain.Entities.Reembolsos;
using FactoryControll.InfraData.Contexto;
using Microsoft.EntityFrameworkCore;

namespace FactoryControll.InfraData.Repositorios;

internal sealed class ReembolsoRepository(FactoryControllDbContext contexto) : Repository<Reembolso>(contexto), IReembolsoRepository
{
    public Task<ResultadoPaginado<ReembolsoResumo>> ListarResumosAsync(
        long? colaboradorId, int pagina, int tamanhoPagina, CancellationToken cancellationToken)
    {
        var consulta = Conjunto.AsNoTracking();
        if (colaboradorId is not null)
            consulta = consulta.Where(r => r.ColaboradorId == colaboradorId);

        return consulta
            .OrderByDescending(r => r.Id)
            .Select(ParaResumo())
            .PaginarAsync(pagina, tamanhoPagina, cancellationToken);
    }

    public Task<ReembolsoResumo?> ObterResumoAsync(long id, CancellationToken cancellationToken) =>
        Conjunto.AsNoTracking().Where(r => r.Id == id).Select(ParaResumo()).SingleOrDefaultAsync(cancellationToken);

    public Task<Comprovante?> ObterComprovanteAsync(long id, CancellationToken cancellationToken) =>
        Conjunto.AsNoTracking()
            .Where(r => r.Id == id)
            .Select(r => new Comprovante(r.ComprovanteNomeArquivo, r.ComprovanteContentType, r.ComprovanteConteudo))
            .SingleOrDefaultAsync(cancellationToken);

    // Projeção traduzida para SQL: o conteúdo do comprovante (bytea) não é lido nas listagens.
    private static System.Linq.Expressions.Expression<Func<Reembolso, ReembolsoResumo>> ParaResumo() => r => new ReembolsoResumo(
        r.Id,
        r.ColaboradorId,
        r.TipoDespesaId,
        r.Titulo,
        r.Descricao,
        r.Valor,
        r.DataDespesa,
        r.Status,
        r.DataCriacao,
        r.ComprovanteNomeArquivo,
        r.ComprovanteContentType);
}
