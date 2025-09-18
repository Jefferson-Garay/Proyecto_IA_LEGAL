using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class RolRepository: IRolRepository
    {
        private readonly LegalAiContext _context;

        public RolRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Rol>> GetAllRolAsync()
        {
            return await _context.Rol.OrderBy(e => e.IdRol).ToListAsync();
        }

        public async Task<Rol?> GetRolByIdAsync(long id)
        {
            return await _context.Rol.FirstOrDefaultAsync(e => e.IdRol == id);
        }

        public async Task<long> CreateRolAsync(Rol rol)
        {
            await _context.Rol.AddAsync(rol);
            await _context.SaveChangesAsync();
            return rol.IdRol;
        }

        public async Task<bool> UpdateRolAsync(Rol rol)
        {
            var existing = await _context.Rol.FindAsync(rol.IdRol);
            if (existing != null)
            {
                _context.Rol.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteRolAsync(long id)
        {
            var entity = await _context.Rol.FindAsync(id);
            if (entity != null)
            {
                _context.Rol.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
