using ClinicaElBuenPastor.Api.Dtos;
using ClinicaElBuenPastor.Api.Exceptions;
using ClinicaElBuenPastor.Api.Models;

namespace ClinicaElBuenPastor.Api.Services;

public class CitaService(IPacienteService pacientes, IMedicoService medicos) : ICitaService
{
    private readonly List<Cita> _citas = [];
    private readonly object _lock = new();
    private int _nextId = 1;

    private const int AnticipacionMinimaMin = 30;
    private const int AnticipacionCancelacionHoras = 2;

    public List<Cita> Listar(EstadoCita? estado, int? medicoId)
    {
        lock (_lock)
            return _citas
                .Where(c => estado is null || c.Estado == estado)
                .Where(c => medicoId is null || c.MedicoId == medicoId)
                .OrderBy(c => c.FechaHora)
                .ToList();
    }

    public Cita Obtener(int id) =>
        _citas.FirstOrDefault(c => c.Id == id)
        ?? throw new NotFoundException($"No existe la cita {id}.");

    public Cita Crear(CitaCrearDto dto)
    {
        lock (_lock)
        {
            pacientes.Obtener(dto.PacienteId);
            medicos.Obtener(dto.MedicoId);

            ValidarFecha(dto.FechaHora);
            ValidarSolapamiento(dto.FechaHora, dto.MedicoId, dto.PacienteId, null);

            var cita = new Cita
            {
                Id = _nextId++,
                PacienteId = dto.PacienteId,
                MedicoId = dto.MedicoId,
                FechaHora = dto.FechaHora,
                Motivo = dto.Motivo
            };
            _citas.Add(cita);
            return cita;
        }
    }

    public Cita Reprogramar(int id, DateTime nuevaFecha)
    {
        lock (_lock)
        {
            var cita = Obtener(id);
            ValidarNoTerminal(cita);
            ValidarFecha(nuevaFecha);
            ValidarSolapamiento(nuevaFecha, cita.MedicoId, cita.PacienteId, cita.Id);

            cita.FechaHora = nuevaFecha;
            cita.Estado = EstadoCita.Pendiente; // una confirmada vuelve a Pendiente
            return cita;
        }
    }

    public Cita Confirmar(int id)
    {
        lock (_lock)
        {
            var cita = Obtener(id);
            if (cita.Estado != EstadoCita.Pendiente)
                throw new BusinessRuleException("Solo se puede confirmar una cita Pendiente.");
            cita.Estado = EstadoCita.Confirmada;
            return cita;
        }
    }

    public Cita Atender(int id)
    {
        lock (_lock)
        {
            var cita = Obtener(id);
            if (cita.Estado != EstadoCita.Confirmada)
                throw new BusinessRuleException("Solo se puede atender una cita Confirmada.");
            cita.Estado = EstadoCita.Atendida;
            return cita;
        }
    }

    public Cita Cancelar(int id)
    {
        lock (_lock)
        {
            var cita = Obtener(id);
            ValidarNoTerminal(cita);
            if (cita.FechaHora - DateTime.Now < TimeSpan.FromHours(AnticipacionCancelacionHoras))
                throw new BusinessRuleException(
                    $"Solo se puede cancelar con {AnticipacionCancelacionHoras} horas de anticipación.");
            cita.Estado = EstadoCita.Cancelada;
            return cita;
        }
    }

    // ---------- Reglas privadas ----------

    private static void ValidarNoTerminal(Cita cita)
    {
        if (cita.Estado is EstadoCita.Atendida or EstadoCita.Cancelada)
            throw new BusinessRuleException($"La cita está {cita.Estado} y ya no admite cambios.");
    }

    private static void ValidarFecha(DateTime fecha)
    {
        if (fecha < DateTime.Now.AddMinutes(AnticipacionMinimaMin))
            throw new BusinessRuleException(
                $"La cita requiere al menos {AnticipacionMinimaMin} minutos de anticipación.");

        if (fecha.Hour < 8 || fecha.AddMinutes(30).TimeOfDay > TimeSpan.FromHours(18))
            throw new BusinessRuleException("La clínica atiende de 08:00 a 18:00.");
    }

    private void ValidarSolapamiento(DateTime inicio, int medicoId, int pacienteId, int? ignorarId)
    {
        var fin = inicio.AddMinutes(30);

        bool Choca(Cita c) =>
            c.Id != ignorarId &&
            c.Estado != EstadoCita.Cancelada &&
            inicio < c.FechaHora.AddMinutes(c.DuracionMinutos) &&
            fin > c.FechaHora;

        if (_citas.Any(c => c.MedicoId == medicoId && Choca(c)))
            throw new ConflictException("El médico ya tiene una cita en ese horario.");

        if (_citas.Any(c => c.PacienteId == pacienteId && Choca(c)))
            throw new ConflictException("El paciente ya tiene una cita en ese horario.");
    }
}
