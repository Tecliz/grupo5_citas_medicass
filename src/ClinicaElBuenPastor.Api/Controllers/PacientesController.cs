using ClinicaElBuenPastor.Api.Dtos;
using ClinicaElBuenPastor.Api.Models;
using ClinicaElBuenPastor.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaElBuenPastor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PacientesController(IPacienteService service) : ControllerBase
{
    [HttpGet] public ActionResult<List<Paciente>> Listar() => Ok(service.Listar());

    [HttpGet("{id:int}")] public ActionResult<Paciente> Obtener(int id) => Ok(service.Obtener(id));

    [HttpPost]
    public ActionResult<Paciente> Crear(PacienteDto dto)
    {
        var p = service.Crear(dto);
        return CreatedAtAction(nameof(Obtener), new { id = p.Id }, p);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Paciente> Actualizar(int id, PacienteDto dto) => Ok(service.Actualizar(id, dto));

    [HttpDelete("{id:int}")]
    public IActionResult Eliminar(int id) { service.Eliminar(id); return NoContent(); }
}
