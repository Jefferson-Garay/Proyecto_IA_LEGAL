using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class JurisdiccionRepository: IJurisdiccionRepository
    {
        private readonly LegalAiContext _context;

        public JurisdiccionRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Jurisdiccion>> GetAllJurisdiccionAsync()
        {
            return await _context.Jurisdiccion.OrderBy(e => e.IdJurisdiccion).ToListAsync();
        }

        public async Task<Jurisdiccion?> GetJurisdiccionByIdAsync(long id)
        {
            return await _context.Jurisdiccion.FirstOrDefaultAsync(e => e.IdJurisdiccion == id);
        }

        public async Task<long> CreateJurisdiccionAsync(Jurisdiccion jurisdiccion)
        {
            await _context.Jurisdiccion.AddAsync(jurisdiccion);
            await _context.SaveChangesAsync();
            return jurisdiccion.IdJurisdiccion;
        }

        public async Task<bool> UpdateJurisdiccionAsync(Jurisdiccion jurisdiccion)
        {
            var existing = await _context.Jurisdiccion.FindAsync(jurisdiccion.IdJurisdiccion);
            if (existing != null)
            {
                _context.Jurisdiccion.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteJurisdiccionAsync(long id)
        {
            var entity = await _context.Jurisdiccion.FindAsync(id);
            if (entity != null)
            {
                _context.Jurisdiccion.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
