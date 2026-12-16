using FactoryControll.Application.Common.Paginacao;
using Microsoft.EntityFrameworkCore;

namespace FactoryControll.InfraData.Repositorios;

internal static class PaginacaoExtensions
{
    /// <summary>Conta o total (antes da paginação) e busca apenas a página pedida. A consulta deve chegar ordenada.</summary>
    public static async Task<ResultadoPaginado<T>> PaginarAsync<T>(
        this IQueryable<T> consulta, int pagina, int tamanhoPagina, CancellationToken cancellationToken)
    {
        var total = await consulta.CountAsync(cancellationToken);
        var itens = await consulta
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync(cancellationToken);

        return new ResultadoPaginado<T>(itens, total, pagina, tamanhoPagina);
    }
}
