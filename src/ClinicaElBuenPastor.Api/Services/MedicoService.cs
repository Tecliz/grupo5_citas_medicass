using ClinicaElBuenPastor.Api.Dtos;
using ClinicaElBuenPastor.Api.Exceptions;
using ClinicaElBuenPastor.Api.Models;

namespace ClinicaElBuenPastor.Api.Services;

public class MedicoService : IMedicoService
{
    private readonly List<Medico> _medicos =
    [
        new() { Id = 1, Nombre = "Dr. Carlos Medina", Especialidad = "Medicina General" },
        new() { Id = 2, Nombre = "Dra. Rosa Quispe", Especialidad = "Pediatría" }
    ];
    private int _nextId = 3;

    public List<Medico> Listar() => _medicos;

    public Medico Obtener(int id) =>
        _medicos.FirstOrDefault(m => m.Id == id)
        ?? throw new NotFoundException($"No existe el médico {id}.");

    public Medico Crear(MedicoDto dto)
    {
        var m = new Medico { Id = _nextId++, Nombre = dto.Nombre, Especialidad = dto.Especialidad };
        _medicos.Add(m);
        return m;
    }

    public Medico Actualizar(int id, MedicoDto dto)
    {
        var m = Obtener(id);
        m.Nombre = dto.Nombre;
        m.Especialidad = dto.Especialidad;
        return m;
    }

    public void Eliminar(int id) => _medicos.Remove(Obtener(id));
}
