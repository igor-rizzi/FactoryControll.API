using FactoryControll.Application.Common.Paginacao;

namespace FactoryControll.UnitTests.Application;

public class ResultadoPaginadoTests
{
    [Theory]
    [InlineData(0, 20, 0)]
    [InlineData(1, 20, 1)]
    [InlineData(20, 20, 1)]
    [InlineData(21, 20, 2)]
    [InlineData(101, 50, 3)]
    public void TotalPaginas_arredonda_para_cima(int total, int tamanhoPagina, int esperado) =>
        Assert.Equal(esperado, new ResultadoPaginado<int>([], total, 1, tamanhoPagina).TotalPaginas);

    [Fact]
    public void Mapear_preserva_os_dados_de_paginacao()
    {
        var resultado = new ResultadoPaginado<int>([1, 2], 42, 3, 2).Mapear(i => i.ToString());

        Assert.Equal(["1", "2"], resultado.Itens);
        Assert.Equal((42, 3, 2), (resultado.Total, resultado.Pagina, resultado.TamanhoPagina));
    }
}
