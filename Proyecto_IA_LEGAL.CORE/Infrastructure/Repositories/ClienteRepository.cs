using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly LegalAiContext _context;

        public ClienteRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Cliente>> GetAllClienteAsync()
        {
            return await _context.Cliente.OrderBy(e => e.IdCliente).ToListAsync();
        }

        public async Task<Cliente?> GetClienteByIdAsync(long id)
        {
            return await _context.Cliente.FirstOrDefaultAsync(e => e.IdCliente == id);
        }

        public async Task<long> CreateClienteAsync(Cliente cliente)
        {
            await _context.Cliente.AddAsync(cliente);
            await _context.SaveChangesAsync();
            return cliente.IdCliente;
        }

        public async Task<bool> UpdateClienteAsync(Cliente cliente)
        {
            var existing = await _context.Cliente.FindAsync(cliente.IdCliente);
            if (existing != null)
            {
                _context.Cliente.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteClienteAsync(long id)
        {
            var entity = await _context.Cliente.FindAsync(id);
            if (entity != null)
            {
                _context.Cliente.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
