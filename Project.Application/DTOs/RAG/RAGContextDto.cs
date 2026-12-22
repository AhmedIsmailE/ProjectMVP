using Project.Application.DTOs.Events;
using Project.Application.DTOs.Observations;
using Project.Application.DTOs.VlmAnalyses;

namespace Project.Application.DTOs.RAG;

public sealed record RAGContextDto(
    int VideoId,
    IReadOnlyList<EventDto> Events,
    IReadOnlyList<ObservationDto> Observations,
    IReadOnlyList<VlmAnalysisDto> VlmAnalyses
);