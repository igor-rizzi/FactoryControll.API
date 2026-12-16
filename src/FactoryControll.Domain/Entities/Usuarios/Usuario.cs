using FactoryControll.Domain.Common;
using FactoryControll.Domain.Entities.Colaboradores;
using FactoryControll.Domain.Entities.Usuarios.Enums;

namespace FactoryControll.Domain.Entities.Usuarios;

/// <summary>
/// Usuário da aplicação. As credenciais (senha, bloqueio, tokens) ficam exclusivamente no ASP.NET Core Identity,
/// que referencia este registro; o domínio não conhece senha nem o Id do Identity.
/// </summary>
public sealed class Usuario : Entity
{
    public const int NomeTamanhoMaximo = 100;
    public const int EmailTamanhoMaximo = 150;

    private Usuario() { }

    public Usuario(string nome, string email, TipoUsuario tipoUsuario, long? colaboradorId = null)
    {
        Atualizar(nome, email, tipoUsuario);
        ColaboradorId = colaboradorId;
    }

    public string Nome { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public TipoUsuario TipoUsuario { get; private set; }

    public long? ColaboradorId { get; private set; }

    public Colaborador? Colaborador { get; private set; }

    public void Atualizar(string nome, string email, TipoUsuario tipoUsuario)
    {
        Nome = Guarda.TextoObrigatorio(nome, "Nome", NomeTamanhoMaximo);
        Email = Guarda.Email(email, "E-mail", EmailTamanhoMaximo);
        TipoUsuario = Guarda.EnumDefinido(tipoUsuario, "Tipo de usuário");
    }
}
