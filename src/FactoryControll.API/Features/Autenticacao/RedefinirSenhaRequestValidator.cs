using FluentValidation;

namespace FactoryControll.API.Features.Autenticacao;

internal sealed class RedefinirSenhaRequestValidator : AbstractValidator<RedefinirSenhaRequest>
{
    public RedefinirSenhaRequestValidator()
    {
        RuleFor(r => r.Email).NotEmpty().EmailAddress();
        RuleFor(r => r.Token).NotEmpty();
        RuleFor(r => r.NovaSenha).NotEmpty();
        RuleFor(r => r.ConfirmacaoNovaSenha).Equal(r => r.NovaSenha).WithMessage("A confirmação deve ser igual à nova senha.");
    }
}
