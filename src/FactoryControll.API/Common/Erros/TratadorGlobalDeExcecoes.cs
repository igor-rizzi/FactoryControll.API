using FactoryControll.Application.Common.Excecoes;
using FactoryControll.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace FactoryControll.API.Common.Erros;

/// <summary>
/// Converte exceções em respostas ProblemDetails (RFC 9457). Controllers NÃO usam try/catch:
/// lançam as exceções da Application/Domain e este tratador escolhe o status HTTP.
/// </summary>
internal sealed partial class TratadorGlobalDeExcecoes(
    IProblemDetailsService problemDetailsService,
    IHostEnvironment ambiente,
    ILogger<TratadorGlobalDeExcecoes> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception excecao, CancellationToken cancellationToken)
    {
        if (excecao is OperationCanceledException && http.RequestAborted.IsCancellationRequested)
            return true; // o cliente desistiu da requisição: nada a responder nem a registrar como erro

        var problema = excecao switch
        {
            ValidacaoException e => new HttpValidationProblemDetails(e.Erros.ToDictionary(k => k.Key, v => v.Value))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Um ou mais campos são inválidos.",
            },
            NaoEncontradoException e => Criar(StatusCodes.Status404NotFound, "Recurso não encontrado.", e.Message),
            ConflitoException e => Criar(StatusCodes.Status409Conflict, "Conflito com o estado atual do recurso.", e.Message),
            AcessoNegadoException e => Criar(StatusCodes.Status403Forbidden, "Acesso negado.", e.Message),
            RegraDeNegocioException e => Criar(StatusCodes.Status422UnprocessableEntity, "Regra de negócio violada.", e.Message),
            BadHttpRequestException e => Criar(e.StatusCode, "Requisição inválida.", e.Message),
            _ => null,
        };

        if (problema is null)
        {
            LogErroNaoTratado(logger, excecao, http.Request.Method, http.Request.Path);
            // Fora de desenvolvimento, nunca exponha detalhes internos (stack trace, SQL, nomes de tabelas).
            problema = Criar(StatusCodes.Status500InternalServerError, "Ocorreu um erro inesperado.",
                ambiente.IsDevelopment() ? excecao.ToString() : null);
        }

        http.Response.StatusCode = problema.Status!.Value;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = http,
            ProblemDetails = problema,
            Exception = excecao,
        });
    }

    private static ProblemDetails Criar(int status, string titulo, string? detalhe) =>
        new() { Status = status, Title = titulo, Detail = detalhe };

    [LoggerMessage(Level = LogLevel.Error, Message = "Erro não tratado em {Metodo} {Caminho}.")]
    private static partial void LogErroNaoTratado(ILogger logger, Exception ex, string metodo, string caminho);
}
