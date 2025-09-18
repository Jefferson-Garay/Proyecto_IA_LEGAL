using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly LegalAiContext _context;

        public UsuarioRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Usuario>> GetAllUsuarioAsync()
        {
            return await _context.Usuario.OrderBy(e => e.IdUsuario).ToListAsync();
        }

        public async Task<Usuario?> GetUsuarioByIdAsync(long id)
        {
            return await _context.Usuario.FirstOrDefaultAsync(e => e.IdUsuario == id);
        }

        public async Task<long> CreateUsuarioAsync(Usuario usuario)
        {
            await _context.Usuario.AddAsync(usuario);
            await _context.SaveChangesAsync();
            return usuario.IdUsuario;
        }

        public async Task<bool> UpdateUsuarioAsync(Usuario usuario)
        {
            var existing = await _context.Usuario.FindAsync(usuario.IdUsuario);
            if (existing != null)
            {
                existing.IdCliente = usuario.IdCliente;
                _context.Usuario.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteUsuarioAsync(long id)
        {
            var entity = await _context.Usuario.FindAsync(id);
            if (entity != null)
            {
                _context.Usuario.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
