using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class VersionArticuloRepository: IVersionArticuloRepository
    {
        private readonly LegalAiContext _context;

        public VersionArticuloRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<VersionArticulo>> GetAllVersionArticuloAsync()
        {
            return await _context.VersionArticulo.OrderBy(e => e.IdVersionArticulo).ToListAsync();
        }

        public async Task<VersionArticulo?> GetVersionArticuloByIdAsync(long id)
        {
            return await _context.VersionArticulo.FirstOrDefaultAsync(e => e.IdVersionArticulo == id);
        }

        public async Task<long> CreateVersionArticuloAsync(VersionArticulo versionArticulo)
        {
            await _context.VersionArticulo.AddAsync(versionArticulo);
            await _context.SaveChangesAsync();
            return versionArticulo.IdVersionArticulo;
        }

        public async Task<bool> UpdateVersionArticuloAsync(VersionArticulo versionArticulo)
        {
            var existing = await _context.VersionArticulo.FindAsync(versionArticulo.IdVersionArticulo);
            if (existing != null)
            {
                existing.IdArticulo = versionArticulo.IdArticulo;
                _context.VersionArticulo.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteVersionArticuloAsync(long id)
        {
            var entity = await _context.VersionArticulo.FindAsync(id);
            if (entity != null)
            {
                _context.VersionArticulo.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
