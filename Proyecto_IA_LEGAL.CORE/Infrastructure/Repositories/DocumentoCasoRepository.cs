using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class DocumentoCasoRepository : IDocumentoCasoRepository
    {
        private readonly LegalAiContext _context;

        public DocumentoCasoRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DocumentoCaso>> GetAllDocumentoCasoAsync()
        {
            return await _context.DocumentoCaso.OrderBy(e => e.IdDocumentoCaso).ToListAsync();
        }

        public async Task<DocumentoCaso?> GetDocumentoCasoByIdAsync(long id)
        {
            return await _context.DocumentoCaso.FirstOrDefaultAsync(e => e.IdDocumentoCaso == id);
        }

        public async Task<long> CreateDocumentoCasoAsync(DocumentoCaso documentoCaso)
        {
            await _context.DocumentoCaso.AddAsync(documentoCaso);
            await _context.SaveChangesAsync();
            return documentoCaso.IdDocumentoCaso;
        }

        public async Task<bool> UpdateDocumentoCasoAsync(DocumentoCaso documentoCaso)
        {
            var existing = await _context.DocumentoCaso.FindAsync(documentoCaso.IdDocumentoCaso);
            if (existing != null)
            {
                existing.IdCaso = documentoCaso.IdCaso;
                _context.DocumentoCaso.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteDocumentoCasoAsync(long id)
        {
            var entity = await _context.DocumentoCaso.FindAsync(id);
            if (entity != null)
            {
                _context.DocumentoCaso.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
