using FactoryControll.Domain.Entities.Usuarios.Enums;

namespace FactoryControll.Application.Common.Autorizacao;

/// <summary>Perfis (roles do Identity). Fonte única dos nomes: use estas constantes, nunca strings soltas.</summary>
public static class Perfis
{
    public const string Administrador = "Administrador";
    public const string AnalistaFinanceiro = "AnalistaFinanceiro";
    public const string Colaborador = "Colaborador";

    public static IReadOnlyList<string> Todos { get; } = [Administrador, AnalistaFinanceiro, Colaborador];

    public static string DoTipoUsuario(TipoUsuario tipo) => tipo switch
    {
        TipoUsuario.Administrador => Administrador,
        TipoUsuario.AnalistaFinanceiro => AnalistaFinanceiro,
        TipoUsuario.Colaborador => Colaborador,
        _ => throw new ArgumentOutOfRangeException(nameof(tipo), tipo, "Tipo de usuário sem perfil associado."),
    };
}
