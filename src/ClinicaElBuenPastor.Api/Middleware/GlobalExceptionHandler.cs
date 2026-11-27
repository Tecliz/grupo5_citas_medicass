using ClinicaElBuenPastor.Api.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaElBuenPastor.Api.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
	public async ValueTask<bool> TryHandleAsync(
		HttpContext context, Exception ex, CancellationToken ct)
	{
		var (status, titulo) = ex switch
		{
			NotFoundException => (404, "Recurso no encontrado"),
			ConflictException => (409, "Conflicto de horario"),
			BusinessRuleException => (422, "Regla de negocio incumplida"),
			_ => (500, "Error interno del servidor")
		};

		context.Response.StatusCode = status;
		await context.Response.WriteAsJsonAsync(new ProblemDetails
		{
			Status = status,
			Title = titulo,
			Detail = status == 500 ? "Ocurrió un error inesperado." : ex.Message
		}, ct);

		return true;
	}
}
