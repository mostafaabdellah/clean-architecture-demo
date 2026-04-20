using FieldServiceScheduling.Domain.Enums;
using FieldServiceScheduling.Domain.ValueObjects;

namespace FieldServiceScheduling.Domain.Exceptions;

public sealed class InvalidJobStateException(JobAssignmentId id, JobStatus current, string operation)
    : DomainException($"Cannot '{operation}' job {id} in status '{current}'.");
