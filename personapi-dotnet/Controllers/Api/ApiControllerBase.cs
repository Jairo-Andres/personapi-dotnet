using Microsoft.AspNetCore.Mvc;
using personapi_dotnet.Services;

namespace personapi_dotnet.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>204 si salió bien; si no, el código que corresponde.</summary>
    protected ActionResult ToNoContent(OperationResult result) =>
        result.Status == OperationStatus.Ok ? NoContent() : ToProblem(result);

    protected ActionResult ToProblem(OperationResult result) => result.Status switch
    {
        OperationStatus.NotFound => NotFound(),
        OperationStatus.Conflict or OperationStatus.Stale => Problem(title: result.Message, statusCode: StatusCodes.Status409Conflict),
        OperationStatus.InvalidField => InvalidField(result.Field, result.Message),
        _ => throw new ArgumentOutOfRangeException(nameof(result), result.Status, "No es un error."),
    };

    protected ActionResult KeyMismatch(string field) =>
        InvalidField(field, "No coincide con el identificador de la URL.");

    private ActionResult InvalidField(string field, string message)
    {
        ModelState.AddModelError(field, message);
        return ValidationProblem(ModelState);
    }
}
