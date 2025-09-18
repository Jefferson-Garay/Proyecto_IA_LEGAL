using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface IEmbeddingClausulaRepository
    {
        Task<IEnumerable<EmbeddingClausula>> GetAllEmbeddingClausulaAsync();
        Task<EmbeddingClausula?> GetEmbeddingClausulaByIdAsync(long id);
        Task<long> CreateEmbeddingClausulaAsync(EmbeddingClausula embeddingClausula);
        Task<bool> UpdateEmbeddingClausulaAsync(EmbeddingClausula embeddingClausula);
        Task DeleteEmbeddingClausulaAsync(long id);
    }
}
