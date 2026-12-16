namespace FactoryControll.Application.Common.Interfaces;

/// <summary>Dados do usuário autenticado na requisição atual. Implementado na API a partir das claims do JWT.</summary>
public interface IUsuarioAtual
{
    long? ColaboradorId { get; }

    /// <summary>Verdadeiro quando o usuário tem a permissão informada ou AcessoTotal.</summary>
    bool PossuiPermissao(string permissao);
}
