using FactoryControll.Domain.Entities.Usuarios;
using FluentValidation;

namespace FactoryControll.API.Features.Usuarios;

internal sealed class UsuarioRequestValidator : AbstractValidator<UsuarioRequest>
{
    public UsuarioRequestValidator()
    {
        RuleFor(r => r.Nome).NotEmpty().MaximumLength(Usuario.NomeTamanhoMaximo);
        RuleFor(r => r.Email).NotEmpty().EmailAddress().MaximumLength(Usuario.EmailTamanhoMaximo);
        RuleFor(r => r.TipoUsuario).IsInEnum();
    }
}
