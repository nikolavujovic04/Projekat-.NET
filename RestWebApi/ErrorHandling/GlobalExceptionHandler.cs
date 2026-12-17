using Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace RestWebApi.ErrorHandling
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is NotFoundException)
            {
                await Results.Problem(
                    title: "Nije pronadjeno",
                    detail: exception.Message,
                    statusCode: StatusCodes.Status404NotFound
                    ).ExecuteAsync(httpContext);
                return true;
            }
            if (exception is KategorijaVecPostojiException ex)
            {
                await Results.Problem(
                    title: "Kategorija vec postoji",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status400BadRequest
                    ).ExecuteAsync(httpContext);
                return true;
            }
            if (exception is AuthException authEx)
            {
                await Results.Problem(
                    title: "Greska pri autentikaciji",
                    detail: authEx.Message,
                    statusCode: StatusCodes.Status400BadRequest
                    ).ExecuteAsync(httpContext);
                return true;
            }
            if (exception is RegistracijaException regEx)
            {
                await Results.Problem(
                    title: "Registracija nije uspela",
                    detail: regEx.Message,
                    statusCode: StatusCodes.Status400BadRequest
                    ).ExecuteAsync(httpContext);
                return true;
            }
            if (exception is FluentValidation.ValidationException valex)
            {
                var errors = valex.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(e => e.Key,
                        e => e.Select(m => m.ErrorMessage).ToArray()
                    );
                await Results.ValidationProblem(errors, title: "Neispravni podaci").ExecuteAsync(httpContext);
                return true;
            }
            // ostalo: 500 bez detalja greske
            return false;
        }
    }
}
