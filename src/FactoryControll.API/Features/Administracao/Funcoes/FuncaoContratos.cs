namespace FactoryControll.API.Features.Administracao.Funcoes;

public sealed record FuncaoRequest(string Nome, string Descricao);

public sealed record FuncaoResponse(long Id, string Nome, string Descricao);
