namespace FactoryControll.API.Features.Administracao.TiposDespesa;

public sealed record TipoDespesaRequest(string Descricao);

public sealed record TipoDespesaResponse(long Id, string Descricao);
