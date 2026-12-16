using FactoryControll.Application.Common.Interfaces;
using FactoryControll.Application.Common.Models;
using FactoryControll.Application.Reembolsos.Models;
using FactoryControll.Domain.Entities.Reembolsos;

namespace FactoryControll.Application.Reembolsos.Interfaces;

public interface IReembolsoRepository : IRepository<Reembolso>
{
    /// <summary>Lista sem carregar o arquivo do comprovante. Filtra por colaborador quando informado.</summary>
    Task<ResultadoPaginado<ReembolsoResumo>> ListarResumosAsync(long? colaboradorId, int pagina, int tamanhoPagina, CancellationToken cancellationToken);

    Task<ReembolsoResumo?> ObterResumoAsync(long id, CancellationToken cancellationToken);

    Task<Comprovante?> ObterComprovanteAsync(long id, CancellationToken cancellationToken);
}
