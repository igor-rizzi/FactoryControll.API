namespace FactoryControll.Application.Common.Autorizacao;

/// <summary>Nomes das claims emitidas no JWT (formato curto, padrão JWT).</summary>
public static class TiposDeClaim
{
    public const string Subject = "sub";
    public const string Nome = "name";
    public const string Email = "email";
    public const string Perfil = "role";
    public const string Permissao = "permissao";
    public const string UsuarioId = "usuario_id";
    public const string ColaboradorId = "colaborador_id";
}
