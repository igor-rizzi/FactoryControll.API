using FactoryControll.Application.Common.Services;

namespace FactoryControll.UnitTests.Application;

public class ModelosEmailTests
{
    [Fact]
    public void Convite_codifica_o_nome_para_evitar_injecao_de_html()
    {
        var email = ModelosEmail.Convite("a@b.com", "<script>alert(1)</script>", "https://app/definir");

        Assert.DoesNotContain("<script>", email.CorpoHtml);
        Assert.Contains("&lt;script&gt;", email.CorpoHtml);
    }

    [Fact]
    public void Convite_inclui_o_link_codificado_e_o_destinatario()
    {
        var email = ModelosEmail.Convite("a@b.com", "Ana", "https://app/definir?email=a%40b.com&token=x");

        Assert.Equal("a@b.com", email.Para);
        Assert.Contains("href=\"https://app/definir?email=a%40b.com&amp;token=x\"", email.CorpoHtml);
    }

    [Fact]
    public void RecuperacaoSenha_contem_apenas_o_link_e_nenhuma_senha()
    {
        var email = ModelosEmail.RecuperacaoSenha("a@b.com", "https://app/definir?token=abc");

        Assert.Contains("https://app/definir?token=abc", email.CorpoHtml);
        Assert.DoesNotContain("senha:", email.CorpoHtml, StringComparison.OrdinalIgnoreCase);
    }
}
