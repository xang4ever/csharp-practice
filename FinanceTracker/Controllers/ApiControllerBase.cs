using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker.Controllers;

/// <summary>
/// Базовый контроллер с общими ответами об ошибках.
/// </summary>
[ApiController]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    protected ObjectResult BadRequestProblem(string detail)
    {
        return Problem(
            detail: detail,
            statusCode: StatusCodes.Status400BadRequest,
            title: "Некорректный запрос");
    }

    protected ObjectResult ConflictProblem(string detail)
    {
        return Problem(
            detail: detail,
            statusCode: StatusCodes.Status409Conflict,
            title: "Конфликт");
    }
}