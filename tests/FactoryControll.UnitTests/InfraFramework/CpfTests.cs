using FactoryControll.InfraFramework.Validacao;

namespace FactoryControll.UnitTests.InfraFramework;

public class CpfTests
{
    [Theory]
    [InlineData("529.982.247-25")]
    [InlineData("52998224725")]
    [InlineData("111.444.777-35")]
    public void EhValido_com_digitos_verificadores_corretos_retorna_verdadeiro(string cpf) =>
        Assert.True(Cpf.EhValido(cpf));

    [Theory]
    [InlineData("111.111.111-11")]
    [InlineData("12345678900")]
    [InlineData("529.982.247-26")]
    [InlineData("5299822472")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void EhValido_com_cpf_invalido_retorna_falso(string? cpf) =>
        Assert.False(Cpf.EhValido(cpf));
}
