using FluentValidation;

namespace FactoryControll.API.Features.Autenticacao;

internal sealed class RecuperarSenhaRequestValidator : AbstractValidator<RecuperarSenhaRequest>
{
    public RecuperarSenhaRequestValidator() => RuleFor(r => r.Email).NotEmpty().EmailAddress();
}
