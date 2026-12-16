namespace FactoryControll.Contracts.Emails;

/// <summary>
/// Mensagem publicada na fila <see cref="Mensageria.TopologiaEmails.Fila"/> e consumida pelo EmailWorker.
/// Contratos são versionados com cuidado: só ADICIONE propriedades opcionais; para mudanças incompatíveis crie uma nova mensagem/fila.
/// </summary>
public sealed record EmailSolicitado(string Para, string Assunto, string CorpoHtml);
