using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class DocumentoGeneradoRepository : IDocumentoGeneradoRepository
    {
        private readonly LegalAiContext _context;

        public DocumentoGeneradoRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DocumentoGenerado>> GetAllDocumentoGeneradoAsync()
        {
            return await _context.DocumentoGenerado.OrderBy(e => e.IdDocumento).ToListAsync();
        }

        public async Task<DocumentoGenerado?> GetDocumentoGeneradoByIdAsync(long id)
        {
            return await _context.DocumentoGenerado.FirstOrDefaultAsync(e => e.IdDocumento == id);
        }

        public async Task<long> CreateDocumentoGeneradoAsync(DocumentoGenerado documentoGenerado)
        {
            await _context.DocumentoGenerado.AddAsync(documentoGenerado);
            await _context.SaveChangesAsync();
            return documentoGenerado.IdDocumento;
        }

        public async Task<bool> UpdateDocumentoGeneradoAsync(DocumentoGenerado documentoGenerado)
        {
            var existing = await _context.DocumentoGenerado.FindAsync(documentoGenerado.IdDocumento);
            if (existing != null)
            {
                existing.IdCliente = documentoGenerado.IdCliente;
                existing.IdUsuario = documentoGenerado.IdUsuario;
                existing.IdPlantilla = documentoGenerado.IdPlantilla;
                _context.DocumentoGenerado.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteDocumentoGeneradoAsync(long id)
        {
            var entity = await _context.DocumentoGenerado.FindAsync(id);
            if (entity != null)
            {
                _context.DocumentoGenerado.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
