using FactoryControll.Domain.Common;
using FactoryControll.Domain.Entities.Colaboradores;

namespace FactoryControll.UnitTests.Domain;

public class ColaboradorTests
{
    private static Colaborador NovoColaborador(DateOnly? dataRescisao = null) =>
        new(
            cpf: "529.982.247-25",
            nome: "  Maria da Silva ",
            email: " Maria.Silva@Empresa.COM ",
            dataNascimento: new DateOnly(1990, 5, 10),
            dataAdmissao: new DateOnly(2020, 1, 15),
            cargoId: 1,
            funcaoId: 2,
            dataRescisao: dataRescisao);

    [Fact]
    public void Normaliza_cpf_nome_e_email()
    {
        var colaborador = NovoColaborador();

        Assert.Equal("52998224725", colaborador.Cpf);
        Assert.Equal("Maria da Silva", colaborador.Nome);
        Assert.Equal("maria.silva@empresa.com", colaborador.Email);
    }

    [Fact]
    public void Colaborador_sem_rescisao_esta_ativo()
    {
        Assert.True(NovoColaborador().EstaAtivoEm(new DateOnly(2026, 6, 1)));
    }

    [Fact]
    public void Colaborador_fica_inativo_a_partir_da_data_de_rescisao()
    {
        var colaborador = NovoColaborador(dataRescisao: new DateOnly(2026, 6, 1));

        Assert.True(colaborador.EstaAtivoEm(new DateOnly(2026, 5, 31)));
        Assert.False(colaborador.EstaAtivoEm(new DateOnly(2026, 6, 1)));
        Assert.False(colaborador.EstaAtivoEm(new DateOnly(2026, 7, 1)));
    }

    [Fact]
    public void Rescisao_anterior_a_admissao_nao_e_aceita()
    {
        Assert.Throws<RegraDeNegocioException>(() => NovoColaborador(dataRescisao: new DateOnly(2019, 12, 31)));
    }

    [Theory]
    [InlineData("1234567890")]
    [InlineData("123456789012")]
    [InlineData("")]
    public void Cpf_deve_ter_onze_digitos(string cpf)
    {
        Assert.Throws<RegraDeNegocioException>(() => new Colaborador(
            cpf, "Maria da Silva", "maria@empresa.com",
            new DateOnly(1990, 5, 10), new DateOnly(2020, 1, 15), 1, 2));
    }
}
