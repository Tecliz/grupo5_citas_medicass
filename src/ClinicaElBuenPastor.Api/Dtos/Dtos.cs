using System.ComponentModel.DataAnnotations;

namespace ClinicaElBuenPastor.Api.Dtos;

public class CitaCrearDto
{
    [Required, Range(1, int.MaxValue)]
    public int PacienteId { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int MedicoId { get; set; }

    [Required]
    public DateTime FechaHora { get; set; }

    [Required, StringLength(200, MinimumLength = 5)]
    public string Motivo { get; set; } = string.Empty;
}

public class CitaReprogramarDto
{
    [Required]
    public DateTime NuevaFechaHora { get; set; }
}

public class PacienteDto
{
    [Required, StringLength(100, MinimumLength = 3)]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(12, MinimumLength = 8)]
    public string Documento { get; set; } = string.Empty;

    [Required, Phone]
    public string Telefono { get; set; } = string.Empty;
}

public class MedicoDto
{
    [Required, StringLength(100, MinimumLength = 3)]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string Especialidad { get; set; } = string.Empty;
}
