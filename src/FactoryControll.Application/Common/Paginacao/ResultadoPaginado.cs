namespace FactoryControll.Application.Common.Paginacao;

public sealed record ResultadoPaginado<T>(IReadOnlyList<T> Itens, int Total, int Pagina, int TamanhoPagina)
{
    public const int TamanhoPaginaPadrao = 20;
    public const int TamanhoPaginaMaximo = 100;

    public int TotalPaginas => TamanhoPagina == 0 ? 0 : (int)Math.Ceiling(Total / (double)TamanhoPagina);

    public ResultadoPaginado<TDestino> Mapear<TDestino>(Func<T, TDestino> mapeamento) =>
        new(Itens.Select(mapeamento).ToList(), Total, Pagina, TamanhoPagina);
}
