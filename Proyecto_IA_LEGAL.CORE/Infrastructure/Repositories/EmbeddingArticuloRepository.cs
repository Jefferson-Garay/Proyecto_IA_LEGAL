using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class EmbeddingArticuloRepository : IEmbeddingArticuloRepository
    {
        private readonly LegalAiContext _context;

        public EmbeddingArticuloRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EmbeddingArticulo>> GetAllEmbeddingArticuloAsync()
        {
            return await _context.EmbeddingArticulo.OrderBy(e => e.IdVersionArticulo).ToListAsync();
        }

        public async Task<EmbeddingArticulo?> GetEmbeddingArticuloByIdAsync(long id)
        {
            return await _context.EmbeddingArticulo.FirstOrDefaultAsync(e => e.IdVersionArticulo == id);
        }

        public async Task<long> CreateEmbeddingArticuloAsync(EmbeddingArticulo embeddingArticulo)
        {
            await _context.EmbeddingArticulo.AddAsync(embeddingArticulo);
            await _context.SaveChangesAsync();
            return embeddingArticulo.IdVersionArticulo;
        }

        public async Task<bool> UpdateEmbeddingArticuloAsync(EmbeddingArticulo embeddingArticulo)
        {
            var existing = await _context.EmbeddingArticulo.FindAsync(embeddingArticulo.IdVersionArticulo);
            if (existing != null)
            {
                _context.EmbeddingArticulo.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteEmbeddingArticuloAsync(long id)
        {
            var entity = await _context.EmbeddingArticulo.FindAsync(id);
            if (entity != null)
            {
                _context.EmbeddingArticulo.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
