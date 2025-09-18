using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class VersionContratoRepository: IVersionContratoRepository
    {
        private readonly LegalAiContext _context;

        public VersionContratoRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<VersionContrato>> GetAllVersionContratoAsync()
        {
            return await _context.VersionContrato.OrderBy(e => e.IdVersion).ToListAsync();
        }

        public async Task<VersionContrato?> GetVersionContratoByIdAsync(long id)
        {
            return await _context.VersionContrato.FirstOrDefaultAsync(e => e.IdVersion == id);
        }

        public async Task<long> CreateVersionContratoAsync(VersionContrato versionContrato)
        {
            await _context.VersionContrato.AddAsync(versionContrato);
            await _context.SaveChangesAsync();
            return versionContrato.IdVersion;
        }

        public async Task<bool> UpdateVersionContratoAsync(VersionContrato versionContrato)
        {
            var existing = await _context.VersionContrato.FindAsync(versionContrato.IdVersion);
            if (existing != null)
            {
                existing.IdContrato = versionContrato.IdContrato;
                _context.VersionContrato.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteVersionContratoAsync(long id)
        {
            var entity = await _context.VersionContrato.FindAsync(id);
            if (entity != null)
            {
                _context.VersionContrato.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
