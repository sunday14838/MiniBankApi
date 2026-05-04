using MiniBankApi.Exceptions;
using System.Text.Json;

namespace MiniBankApi.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(
           RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(
           HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleException(
                    context,
                    ex);
            }
        }

        private static async Task HandleException(
           HttpContext context,
           Exception ex)
        {
            context.Response.ContentType =
                 "application/json";

            context.Response.StatusCode =
              ex switch
              {
                  NotFoundException =>
                    StatusCodes.Status404NotFound,

                  InsufficientFundsException =>
                    StatusCodes.Status400BadRequest,

                  _ =>
                    StatusCodes.Status500InternalServerError
              };

            var response = new
            {
                error = ex.Message
            };

            await context.Response.WriteAsync(
              JsonSerializer.Serialize(
                 response));
        }
    }
}
