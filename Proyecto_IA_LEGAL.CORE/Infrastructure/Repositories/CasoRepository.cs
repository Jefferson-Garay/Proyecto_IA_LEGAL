using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class CasoRepository : ICasoRepository
    {
        private readonly LegalAiContext _context;

        public CasoRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Caso>> GetAllCasoAsync()
        {
            return await _context.Caso.OrderBy(e => e.IdCaso).ToListAsync();
        }

        public async Task<Caso?> GetCasoByIdAsync(long id)
        {
            return await _context.Caso.FirstOrDefaultAsync(e => e.IdCaso == id);
        }

        public async Task<long> CreateCasoAsync(Caso caso)
        {
            await _context.Caso.AddAsync(caso);
            await _context.SaveChangesAsync();
            return caso.IdCaso;
        }

        public async Task<bool> UpdateCasoAsync(Caso caso)
        {
            var existing = await _context.Caso.FindAsync(caso.IdCaso);
            if (existing != null)
            {
                existing.IdCliente = caso.IdCliente;
                existing.IdUsuarioResponsable = caso.IdUsuarioResponsable;
                _context.Caso.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteCasoAsync(long id)
        {
            var entity = await _context.Caso.FindAsync(id);
            if (entity != null)
            {
                _context.Caso.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
