using System.Net;
using System.Text.Json;

namespace BancoDigitalAPI.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        context.Response.StatusCode =
            (int)HttpStatusCode.InternalServerError;

        context.Response.ContentType = "application/json";

        var resposta = new
        {
            status = 500,
            mensagem = "Ocorreu um erro interno no servidor."
        };

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(resposta)
        );
    }
}