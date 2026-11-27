namespace ClinicaElBuenPastor.Api.Exceptions;

public class NotFoundException(string mensaje) : Exception(mensaje);
public class ConflictException(string mensaje) : Exception(mensaje);
public class BusinessRuleException(string mensaje) : Exception(mensaje);
