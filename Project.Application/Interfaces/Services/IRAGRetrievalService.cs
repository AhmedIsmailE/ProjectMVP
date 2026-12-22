using Project.Application.DTOs.RAG;

namespace Project.Application.Interfaces.Services;

public interface IRAGRetrievalService
{
    Task<RAGContextDto> GetContextByVideoIdAsync(
        int videoId,
        CancellationToken cancellationToken = default);
}