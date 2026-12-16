namespace FactoryControll.API.Features.Administracao.Cargos;

public sealed record CargoRequest(string Nome, string Descricao);

public sealed record CargoResponse(long Id, string Nome, string Descricao);
