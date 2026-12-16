namespace FactoryControll.Application.Common.Configuracoes;

public sealed class FrontEndOptions
{
    public const string Secao = "FrontEnd";

    /// <summary>Página do front-end que recebe ?email=...&amp;token=... e chama /api/autenticacao/redefinir-senha.</summary>
    public string UrlDefinicaoSenha { get; set; } = string.Empty;
}
