using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class ContratoRepository : IContratoRepository
    {
        private readonly LegalAiContext _context;

        public ContratoRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Contrato>> GetAllContratoAsync()
        {
            return await _context.Contrato.OrderBy(e => e.IdContrato).ToListAsync();
        }

        public async Task<Contrato?> GetContratoByIdAsync(long id)
        {
            return await _context.Contrato.FirstOrDefaultAsync(e => e.IdContrato == id);
        }

        public async Task<long> CreateContratoAsync(Contrato contrato)
        {
            await _context.Contrato.AddAsync(contrato);
            await _context.SaveChangesAsync();
            return contrato.IdContrato;
        }

        public async Task<bool> UpdateContratoAsync(Contrato contrato)
        {
            var existing = await _context.Contrato.FindAsync(contrato.IdContrato);
            if (existing != null)
            {
                existing.IdCliente = contrato.IdCliente;
                _context.Contrato.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteContratoAsync(long id)
        {
            var entity = await _context.Contrato.FindAsync(id);
            if (entity != null)
            {
                _context.Contrato.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
