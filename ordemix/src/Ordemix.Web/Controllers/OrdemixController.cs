using Microsoft.AspNetCore.Mvc;
using Ordemix.Web.Http;

namespace Ordemix.Web.Controllers;

[ApiController]
public abstract class OrdemixController : ControllerBase
{
    protected IActionResult Success<T>(string message, T? data) =>
        Ok(new ResponseEnvelope<T>(true, message, data));

    protected IActionResult CreatedResource<T>(string message, T data, string location) =>
        Created(location, new ResponseEnvelope<T>(true, message, data));

    protected IActionResult MapFailure(int statusCode, string? detail)
    {
        if (statusCode == StatusCodes.Status404NotFound)
            return NotFoundProblem();
        if (statusCode == StatusCodes.Status409Conflict)
            return ConflictProblem(detail ?? "");

        return BusinessProblem(detail ?? "");
    }

    protected IActionResult BusinessProblem(string detail) =>
        Problem(
            type: "https://ordemix.local/problems/business-rule",
            title: "Não foi possível concluir a operação",
            statusCode: StatusCodes.Status400BadRequest,
            detail: detail);

    protected IActionResult NotFoundProblem() =>
        Problem(
            type: "https://ordemix.local/problems/not-found",
            title: "Registro não encontrado",
            statusCode: StatusCodes.Status404NotFound,
            detail: "Registro não encontrado.");

    protected IActionResult ConflictProblem(string detail) =>
        Problem(
            type: "https://ordemix.local/problems/conflict",
            title: "Conflito de atualização",
            statusCode: StatusCodes.Status409Conflict,
            detail: detail);
}
