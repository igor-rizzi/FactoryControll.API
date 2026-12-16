namespace FactoryControll.Application.Common.Autorizacao;

/// <summary>
/// Permissões (claims "permissao" dos perfis). Cada permissão é também o nome de uma policy de autorização:
/// use [Authorize(Policy = Permissoes.X)]. <see cref="AcessoTotal"/> satisfaz qualquer permissão.
/// </summary>
public static class Permissoes
{
    public const string AcessoTotal = "AcessoTotal";

    public const string ReembolsoListar = "Reembolso:Listar";
    public const string ReembolsoVisualizar = "Reembolso:Visualizar";
    public const string ReembolsoCriar = "Reembolso:Criar";
    public const string ReembolsoEditar = "Reembolso:Editar";
    public const string ReembolsoCancelar = "Reembolso:Cancelar";
    public const string ReembolsoAprovar = "Reembolso:Aprovar";
    public const string RelatorioVisualizar = "Relatorio:Visualizar";

    public static IReadOnlyList<string> Todas { get; } =
    [
        AcessoTotal, ReembolsoListar, ReembolsoVisualizar, ReembolsoCriar, ReembolsoEditar,
        ReembolsoCancelar, ReembolsoAprovar, RelatorioVisualizar,
    ];

    /// <summary>Permissões concedidas a cada perfil. O seed sincroniza o banco com este mapa a cada inicialização.</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> PorPerfil { get; } = new Dictionary<string, IReadOnlyList<string>>
    {
        [Perfis.Administrador] = [AcessoTotal],
        [Perfis.AnalistaFinanceiro] = [ReembolsoListar, ReembolsoVisualizar, ReembolsoAprovar, RelatorioVisualizar],
        [Perfis.Colaborador] = [ReembolsoListar, ReembolsoCriar, ReembolsoEditar, ReembolsoCancelar],
    };
}
