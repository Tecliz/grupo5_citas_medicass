using ClinicaElBuenPastor.Api.Dtos;
using ClinicaElBuenPastor.Api.Models;
using ClinicaElBuenPastor.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaElBuenPastor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicosController(IMedicoService service) : ControllerBase
{
    [HttpGet] public ActionResult<List<Medico>> Listar() => Ok(service.Listar());

    [HttpGet("{id:int}")] public ActionResult<Medico> Obtener(int id) => Ok(service.Obtener(id));

    [HttpPost]
    public ActionResult<Medico> Crear(MedicoDto dto)
    {
        var m = service.Crear(dto);
        return CreatedAtAction(nameof(Obtener), new { id = m.Id }, m);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Medico> Actualizar(int id, MedicoDto dto) => Ok(service.Actualizar(id, dto));

    [HttpDelete("{id:int}")]
    public IActionResult Eliminar(int id) { service.Eliminar(id); return NoContent(); }
}
