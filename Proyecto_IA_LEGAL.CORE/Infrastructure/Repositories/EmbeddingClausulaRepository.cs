using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class EmbeddingClausulaRepository: IEmbeddingClausulaRepository
    {
        private readonly LegalAiContext _context;

        public EmbeddingClausulaRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EmbeddingClausula>> GetAllEmbeddingClausulaAsync()
        {
            return await _context.EmbeddingClausula.OrderBy(e => e.IdClausula).ToListAsync();
        }

        public async Task<EmbeddingClausula?> GetEmbeddingClausulaByIdAsync(long id)
        {
            return await _context.EmbeddingClausula.FirstOrDefaultAsync(e => e.IdClausula == id);
        }

        public async Task<long> CreateEmbeddingClausulaAsync(EmbeddingClausula embeddingClausula)
        {
            await _context.EmbeddingClausula.AddAsync(embeddingClausula);
            await _context.SaveChangesAsync();
            return embeddingClausula.IdClausula;
        }

        public async Task<bool> UpdateEmbeddingClausulaAsync(EmbeddingClausula embeddingClausula)
        {
            var existing = await _context.EmbeddingClausula.FindAsync(embeddingClausula.IdClausula);
            if (existing != null)
            {
                _context.EmbeddingClausula.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteEmbeddingClausulaAsync(long id)
        {
            var entity = await _context.EmbeddingClausula.FindAsync(id);
            if (entity != null)
            {
                _context.EmbeddingClausula.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
