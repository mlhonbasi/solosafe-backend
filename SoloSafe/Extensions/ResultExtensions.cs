using Microsoft.AspNetCore.Mvc;
using SoloSafe.Application.Common.Results;

namespace SoloSafe.API.Extensions
{
    public static class ResultExtensions
    {
        public static IActionResult ToActionResult<T>(this Result<T> result)
            => result.IsSuccess
                ? new OkObjectResult(result.Value)
                : result.Error!.ToProblemDetailsResult();

        public static IActionResult ToProblemDetailsResult(this Error error)
        {
            var statusCode = error.Type switch
            {
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Authentication => StatusCodes.Status401Unauthorized,
                ErrorType.Authorization => StatusCodes.Status403Forbidden,
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status500InternalServerError
            };

            var problem = new ProblemDetails
            {
                Type = $"https://solosafe.app/errors/{error.Code}",
                Title = error.Type.ToString(),
                Status = statusCode,
                Detail = error.Message
            };
            problem.Extensions["code"] = error.Code;

            return new ObjectResult(problem) { StatusCode = statusCode };
        }
    }
}
