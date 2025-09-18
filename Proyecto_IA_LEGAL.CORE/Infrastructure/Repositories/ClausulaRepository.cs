using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class ClausulaRepository : IClausulaRepository
    {
        private readonly LegalAiContext _context;

        public ClausulaRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Clausula>> GetAllClausulaAsync()
        {
            return await _context.Clausula.OrderBy(e => e.IdClausula).ToListAsync();
        }

        public async Task<Clausula?> GetClausulaByIdAsync(long id)
        {
            return await _context.Clausula.FirstOrDefaultAsync(e => e.IdClausula == id);
        }

        public async Task<long> CreateClausulaAsync(Clausula clausula)
        {
            await _context.Clausula.AddAsync(clausula);
            await _context.SaveChangesAsync();
            return clausula.IdClausula;
        }

        public async Task<bool> UpdateClausulaAsync(Clausula clausula)
        {
            var existing = await _context.Clausula.FindAsync(clausula.IdClausula);
            if (existing != null)
            {
                existing.IdVersion = clausula.IdVersion;
                _context.Clausula.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteClausulaAsync(long id)
        {
            var entity = await _context.Clausula.FindAsync(id);
            if (entity != null)
            {
                _context.Clausula.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
