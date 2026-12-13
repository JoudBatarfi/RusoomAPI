using Microsoft.AspNetCore.Mvc;
using Rusoom.Common.Results;

namespace Rusoom.Extensions
{
    public static class ControllerExtensions
    {
        public static ObjectResult ToProblemDetails(this ControllerBase controller, Error error)
        {
            int statusCode = error.ErrorType switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ErrorType.ServiceUnavailable => StatusCodes.Status503ServiceUnavailable,
                ErrorType.Failure => StatusCodes.Status500InternalServerError,
                ErrorType.TooManyRequests => StatusCodes.Status429TooManyRequests,
                _ => StatusCodes.Status500InternalServerError
            };
            return controller.Problem(detail: error.Message, statusCode: statusCode, 
                extensions: new Dictionary<string, object?>
                {
                    ["code"] = error.Code,
                });
        }
    }
}
