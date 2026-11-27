using ClinicaElBuenPastor.Api.Dtos;
using ClinicaElBuenPastor.Api.Models;
using ClinicaElBuenPastor.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaElBuenPastor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CitasController(ICitaService service) : ControllerBase
{
    /// <summary>Lista citas con filtros opcionales.</summary>
    [HttpGet]
    public ActionResult<List<Cita>> Listar([FromQuery] EstadoCita? estado, [FromQuery] int? medicoId)
        => Ok(service.Listar(estado, medicoId));

    [HttpGet("{id:int}")]
    public ActionResult<Cita> Obtener(int id) => Ok(service.Obtener(id));

    /// <summary>Registra una nueva cita.</summary>
    [HttpPost]
    public ActionResult<Cita> Crear(CitaCrearDto dto)
    {
        var cita = service.Crear(dto);
        return CreatedAtAction(nameof(Obtener), new { id = cita.Id }, cita);
    }

    [HttpPut("{id:int}/reprogramar")]
    public ActionResult<Cita> Reprogramar(int id, CitaReprogramarDto dto)
        => Ok(service.Reprogramar(id, dto.NuevaFechaHora));

    [HttpPatch("{id:int}/confirmar")]
    public ActionResult<Cita> Confirmar(int id) => Ok(service.Confirmar(id));

    [HttpPatch("{id:int}/atender")]
    public ActionResult<Cita> Atender(int id) => Ok(service.Atender(id));

    /// <summary>Cancela la cita (borrado lógico).</summary>
    [HttpDelete("{id:int}")]
    public ActionResult<Cita> Cancelar(int id) => Ok(service.Cancelar(id));
}
