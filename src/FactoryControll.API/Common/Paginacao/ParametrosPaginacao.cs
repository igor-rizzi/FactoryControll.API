using FactoryControll.Application.Common.Models;

namespace FactoryControll.API.Common.Paginacao;

/// <summary>Query string de listagens: ?pagina=1&amp;tamanhoPagina=20.</summary>
public sealed class ParametrosPaginacao
{
    public int Pagina { get; init; } = 1;

    public int TamanhoPagina { get; init; } = ResultadoPaginado<object>.TamanhoPaginaPadrao;
}
