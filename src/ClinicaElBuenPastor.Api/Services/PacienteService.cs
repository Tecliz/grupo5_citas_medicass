using ClinicaElBuenPastor.Api.Dtos;
using ClinicaElBuenPastor.Api.Exceptions;
using ClinicaElBuenPastor.Api.Models;

namespace ClinicaElBuenPastor.Api.Services;

public class PacienteService : IPacienteService
{
    private readonly List<Paciente> _pacientes =
    [
        new() { Id = 1, Nombre = "Ana Torres", Documento = "45678912", Telefono = "987654321" },
        new() { Id = 2, Nombre = "Luis Rojas", Documento = "70123456", Telefono = "912345678" }
    ];
    private int _nextId = 3;

    public List<Paciente> Listar() => _pacientes;

    public Paciente Obtener(int id) =>
        _pacientes.FirstOrDefault(p => p.Id == id)
        ?? throw new NotFoundException($"No existe el paciente {id}.");

    public Paciente Crear(PacienteDto dto)
    {
        if (_pacientes.Any(p => p.Documento == dto.Documento))
            throw new ConflictException("Ya existe un paciente con ese documento.");

        var p = new Paciente
        {
            Id = _nextId++,
            Nombre = dto.Nombre,
            Documento = dto.Documento,
            Telefono = dto.Telefono
        };
        _pacientes.Add(p);
        return p;
    }

    public Paciente Actualizar(int id, PacienteDto dto)
    {
        var p = Obtener(id);
        p.Nombre = dto.Nombre;
        p.Documento = dto.Documento;
        p.Telefono = dto.Telefono;
        return p;
    }

    public void Eliminar(int id) => _pacientes.Remove(Obtener(id));
}
