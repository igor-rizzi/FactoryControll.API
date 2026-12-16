namespace FactoryControll.InfraFramework.DependencyInjection;

/// <summary>
/// Marcador de convenção: classes sem estado que o implementam são registradas como Singleton
/// para todas as suas interfaces (ver <see cref="RegistroPorConvencaoExtensions"/>).
/// </summary>
public interface ISingletonDependency;
