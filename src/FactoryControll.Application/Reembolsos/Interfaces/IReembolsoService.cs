using FactoryControll.Application.Common.Models;
using FactoryControll.Application.Reembolsos.Models;

namespace FactoryControll.Application.Reembolsos.Interfaces;

/// <summary>
/// Casos de uso de reembolso. Aplica o escopo de dados do usuário atual: quem não tem Reembolso:Visualizar
/// (ou AcessoTotal) só enxerga e altera os próprios reembolsos; para os demais, eles "não existem" (404).
/// </summary>
public interface IReembolsoService
{
    Task<ResultadoPaginado<ReembolsoResumo>> ListarAsync(int pagina, int tamanhoPagina, CancellationToken cancellationToken);

    Task<ReembolsoResumo> ObterAsync(long id, CancellationToken cancellationToken);

    Task<Comprovante> ObterComprovanteAsync(long id, CancellationToken cancellationToken);

    Task<ReembolsoResumo> SolicitarAsync(SolicitacaoReembolso solicitacao, CancellationToken cancellationToken);

    Task<ReembolsoResumo> AlterarAsync(long id, AlteracaoReembolso alteracao, CancellationToken cancellationToken);

    Task CancelarAsync(long id, CancellationToken cancellationToken);

    Task<ReembolsoResumo> AprovarAsync(long id, CancellationToken cancellationToken);

    Task<ReembolsoResumo> ReprovarAsync(long id, CancellationToken cancellationToken);

    Task<ReembolsoResumo> MarcarComoPagoAsync(long id, CancellationToken cancellationToken);
}
