
using Project.Domain.Enums;

namespace Project.Application.DTOs.Events;

public sealed record UpdateEventRequest(
    string? IncidentId,
    string? EventStage,
    EventPriority Priority,
    string? Description
);
