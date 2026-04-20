using FieldServiceScheduling.Domain.ValueObjects;

namespace FieldServiceScheduling.Domain.Exceptions;

public sealed class TechnicianNotAvailableException(TechnicianId technicianId, TimeSlot slot)
    : DomainException($"Technician {technicianId} is not available during {slot}.");
