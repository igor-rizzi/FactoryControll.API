namespace FactoryControll.InfraData.Inicializacao;

public sealed class BancoDeDadosOptions
{
    public const string Secao = "Database";

    /// <summary>
    /// Aplica as migrations ao iniciar. Use em desenvolvimento/testes; em produção prefira aplicar no pipeline
    /// de deploy (dotnet ef migrations bundle / script) antes de subir a nova versão.
    /// </summary>
    public bool AplicarMigrationsNaInicializacao { get; init; }
}
