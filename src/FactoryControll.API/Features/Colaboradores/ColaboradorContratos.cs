namespace FactoryControll.API.Features.Colaboradores;

/// <summary>Datas no formato ISO (yyyy-MM-dd). O CPF pode vir com ou sem máscara.</summary>
public sealed record ColaboradorRequest(
    string Cpf,
    string Nome,
    string Email,
    DateOnly DataNascimento,
    DateOnly DataAdmissao,
    DateOnly? DataRescisao,
    long CargoId,
    long FuncaoId);

public sealed record ColaboradorResponse(
    long Id,
    string Cpf,
    string Nome,
    string Email,
    DateOnly DataNascimento,
    DateOnly DataAdmissao,
    DateOnly? DataRescisao,
    long CargoId,
    long FuncaoId,
    bool Ativo);
