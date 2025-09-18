using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class ConsentimientoRepository : IConsentimientoRepository
    {
        private readonly LegalAiContext _context;

        public ConsentimientoRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Consentimiento>> GetAllConsentimientoAsync()
        {
            return await _context.Consentimiento.OrderBy(e => e.IdConsentimiento).ToListAsync();
        }

        public async Task<Consentimiento?> GetConsentimientoByIdAsync(long id)
        {
            return await _context.Consentimiento.FirstOrDefaultAsync(e => e.IdConsentimiento == id);
        }

        public async Task<long> CreateConsentimientoAsync(Consentimiento consentimiento)
        {
            await _context.Consentimiento.AddAsync(consentimiento);
            await _context.SaveChangesAsync();
            return consentimiento.IdConsentimiento;
        }

        public async Task<bool> UpdateConsentimientoAsync(Consentimiento consentimiento)
        {
            var existing = await _context.Consentimiento.FindAsync(consentimiento.IdConsentimiento);
            if (existing != null)
            {
                existing.IdCliente = consentimiento.IdCliente;
                existing.IdUsuario = consentimiento.IdUsuario;
                _context.Consentimiento.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteConsentimientoAsync(long id)
        {
            var entity = await _context.Consentimiento.FindAsync(id);
            if (entity != null)
            {
                _context.Consentimiento.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
