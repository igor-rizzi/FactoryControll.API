using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FactoryControll.API.Common.Validacao;

/// <summary>
/// Filtro global: valida cada argumento da action que tenha um IValidator registrado e responde 400
/// (ValidationProblemDetails, chaves em camelCase) antes de chegar ao controller. Nenhum controller valida manualmente.
/// </summary>
internal sealed class FiltroDeValidacao(ProblemDetailsFactory problemDetailsFactory) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext contexto, ActionExecutionDelegate proximo)
    {
        var erros = new ModelStateDictionary();

        foreach (var argumento in contexto.ActionArguments.Values.OfType<object>())
        {
            var tipoValidador = typeof(IValidator<>).MakeGenericType(argumento.GetType());
            if (contexto.HttpContext.RequestServices.GetService(tipoValidador) is not IValidator validador)
                continue;

            var resultado = await validador.ValidateAsync(new ValidationContext<object>(argumento), contexto.HttpContext.RequestAborted);
            foreach (var falha in resultado.Errors)
                erros.AddModelError(ParaCamelCase(falha.PropertyName), falha.ErrorMessage);
        }

        if (erros.IsValid)
        {
            await proximo();
            return;
        }

        var problema = problemDetailsFactory.CreateValidationProblemDetails(contexto.HttpContext, erros, StatusCodes.Status400BadRequest);
        contexto.Result = new BadRequestObjectResult(problema);
    }

    private static string ParaCamelCase(string caminho) =>
        string.Join('.', caminho.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName));
}
