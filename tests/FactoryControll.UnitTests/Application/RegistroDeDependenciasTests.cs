using FactoryControll.Application;
using FactoryControll.Application.Colaboradores.Services;
using FactoryControll.Application.Crud.Interfaces;
using FactoryControll.Application.Crud.Services;
using FactoryControll.Application.Reembolsos.Interfaces;
using FactoryControll.Application.Reembolsos.Services;
using FactoryControll.Application.Usuarios.Services;
using FactoryControll.Domain.Entities.Administracao;
using FactoryControll.Domain.Entities.Colaboradores;
using FactoryControll.Domain.Entities.Usuarios;
using FactoryControll.InfraFramework.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FactoryControll.UnitTests.Application;

/// <summary>Garante as convenções de registro por marcador (IScopedDependency/ISingletonDependency).</summary>
public class RegistroDeDependenciasTests
{
    private static readonly IServiceCollection Servicos = new ServiceCollection()
        .AddApplication(new ConfigurationBuilder().Build());

    [Fact]
    public void CrudService_generico_e_registrado_como_fallback_scoped()
    {
        var registro = Assert.Single(Servicos, s => s.ServiceType == typeof(ICrudService<>));

        Assert.Equal(typeof(CrudService<>), registro.ImplementationType);
        Assert.Equal(ServiceLifetime.Scoped, registro.Lifetime);
    }

    [Theory]
    [InlineData(typeof(ICrudService<Usuario>), typeof(UsuarioService))]
    [InlineData(typeof(ICrudService<Colaborador>), typeof(ColaboradorService))]
    [InlineData(typeof(IReembolsoService), typeof(ReembolsoService))]
    public void Servicos_especializados_sao_registrados_pelo_tipo_fechado(Type servico, Type implementacao)
    {
        var registro = Assert.Single(Servicos, s => s.ServiceType == servico);

        Assert.Equal(implementacao, registro.ImplementationType);
        Assert.Equal(ServiceLifetime.Scoped, registro.Lifetime);
    }

    [Fact]
    public void Cadastros_simples_nao_precisam_de_servico_proprio() =>
        Assert.DoesNotContain(Servicos, s => s.ServiceType == typeof(ICrudService<Cargo>));

    [Fact]
    public void Interfaces_marcadoras_nao_sao_registradas_como_servico() =>
        Assert.DoesNotContain(Servicos, s =>
            s.ServiceType == typeof(IScopedDependency) || s.ServiceType == typeof(ISingletonDependency));
}
