using System.Net;
using FactoryControll.Application.Common.Models;

namespace FactoryControll.Application.Common.Services;

/// <summary>
/// Modelos de e-mail. Todo valor vindo do usuário passa por HtmlEncode antes de entrar no HTML.
/// E-mails NUNCA contêm senhas: o acesso é sempre definido pelo próprio usuário através de link com token.
/// </summary>
public static class ModelosEmail
{
    public static MensagemEmail Convite(string para, string nome, string linkDefinicaoSenha) => new(
        para,
        "Bem-vindo(a) ao FactoryControll",
        Layout(
            "Seu acesso foi criado",
            $"""
            <p style="color:#374151">Olá, {WebUtility.HtmlEncode(nome)}!</p>
            <p style="color:#374151">Seu acesso ao FactoryControll foi criado. Para começar, clique no botão abaixo e defina a sua senha.</p>
            """,
            linkDefinicaoSenha,
            "Definir minha senha"));

    public static MensagemEmail RecuperacaoSenha(string para, string linkDefinicaoSenha) => new(
        para,
        "Recuperação de senha - FactoryControll",
        Layout(
            "Recuperação de senha",
            """
            <p style="color:#374151">Recebemos uma solicitação para redefinir a senha da sua conta.</p>
            <p style="color:#374151">Se não foi você, ignore este e-mail.</p>
            """,
            linkDefinicaoSenha,
            "Redefinir senha"));

    private static string Layout(string titulo, string conteudo, string link, string textoBotao)
    {
        var linkSeguro = WebUtility.HtmlEncode(link);

        return $"""
            <div style="font-family:Arial,sans-serif;max-width:600px;margin:0 auto">
              <div style="background-color:#1a56db;padding:24px;text-align:center">
                <h1 style="color:#ffffff;margin:0">FactoryControll</h1>
              </div>
              <div style="padding:32px;background-color:#f9fafb">
                <h2 style="color:#111827">{titulo}</h2>
                {conteudo}
                <div style="text-align:center;margin:32px 0">
                  <a href="{linkSeguro}" style="background-color:#1a56db;color:#ffffff;padding:14px 28px;text-decoration:none;border-radius:6px;font-weight:bold;display:inline-block">{textoBotao}</a>
                </div>
                <p style="color:#6b7280;font-size:14px">Este link expira em 24 horas.</p>
              </div>
              <div style="background-color:#e5e7eb;padding:16px;text-align:center">
                <p style="color:#6b7280;font-size:12px;margin:0">© FactoryControll. Todos os direitos reservados.</p>
              </div>
            </div>
            """;
    }
}
