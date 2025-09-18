using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface IEmbeddingArticuloRepository
    {
        Task<IEnumerable<EmbeddingArticulo>> GetAllEmbeddingArticuloAsync();
        Task<EmbeddingArticulo?> GetEmbeddingArticuloByIdAsync(long id);
        Task<long> CreateEmbeddingArticuloAsync(EmbeddingArticulo embeddingArticulo);
        Task<bool> UpdateEmbeddingArticuloAsync(EmbeddingArticulo embeddingArticulo);
        Task DeleteEmbeddingArticuloAsync(long id);
    }
}
