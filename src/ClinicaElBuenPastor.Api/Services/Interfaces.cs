using ClinicaElBuenPastor.Api.Dtos;
using ClinicaElBuenPastor.Api.Models;

namespace ClinicaElBuenPastor.Api.Services;

public interface IPacienteService
{
	List<Paciente> Listar();
	Paciente Obtener(int id);
	Paciente Crear(PacienteDto dto);
	Paciente Actualizar(int id, PacienteDto dto);
	void Eliminar(int id);
}

public interface IMedicoService
{
	List<Medico> Listar();
	Medico Obtener(int id);
	Medico Crear(MedicoDto dto);
	Medico Actualizar(int id, MedicoDto dto);
	void Eliminar(int id);
}

public interface ICitaService
{
	List<Cita> Listar(EstadoCita? estado, int? medicoId);
	Cita Obtener(int id);
	Cita Crear(CitaCrearDto dto);
	Cita Reprogramar(int id, DateTime nuevaFecha);
	Cita Confirmar(int id);
	Cita Atender(int id);
	Cita Cancelar(int id);
}
