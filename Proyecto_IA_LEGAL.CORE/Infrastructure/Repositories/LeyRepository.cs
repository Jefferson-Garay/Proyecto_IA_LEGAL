using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class LeyRepository: ILeyRepository
    {
        private readonly LegalAiContext _context;

        public LeyRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Ley>> GetAllLeyAsync()
        {
            return await _context.Ley.OrderBy(e => e.IdLey).ToListAsync();
        }

        public async Task<Ley?> GetLeyByIdAsync(long id)
        {
            return await _context.Ley.FirstOrDefaultAsync(e => e.IdLey == id);
        }

        public async Task<long> CreateLeyAsync(Ley ley)
        {
            await _context.Ley.AddAsync(ley);
            await _context.SaveChangesAsync();
            return ley.IdLey;
        }

        public async Task<bool> UpdateLeyAsync(Ley ley)
        {
            var existing = await _context.Ley.FindAsync(ley.IdLey);
            if (existing != null)
            {
                existing.IdJurisdiccion = ley.IdJurisdiccion;
                _context.Ley.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteLeyAsync(long id)
        {
            var entity = await _context.Ley.FindAsync(id);
            if (entity != null)
            {
                _context.Ley.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
