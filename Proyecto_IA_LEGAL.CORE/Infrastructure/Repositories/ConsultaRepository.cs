using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class ConsultaRepository : IConsultaRepository
    {
        private readonly LegalAiContext _context;

        public ConsultaRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Consulta>> GetAllConsultaAsync()
        {
            return await _context.Consulta.OrderBy(e => e.IdConsulta).ToListAsync();
        }

        public async Task<Consulta?> GetConsultaByIdAsync(long id)
        {
            return await _context.Consulta.FirstOrDefaultAsync(e => e.IdConsulta == id);
        }

        public async Task<long> CreateConsultaAsync(Consulta consulta)
        {
            await _context.Consulta.AddAsync(consulta);
            await _context.SaveChangesAsync();
            return consulta.IdConsulta;
        }

        public async Task<bool> UpdateConsultaAsync(Consulta consulta)
        {
            var existing = await _context.Consulta.FindAsync(consulta.IdConsulta);
            if (existing != null)
            {
                existing.IdCliente = consulta.IdCliente;
                existing.IdUsuario = consulta.IdUsuario;
                _context.Consulta.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteConsultaAsync(long id)
        {
            var entity = await _context.Consulta.FindAsync(id);
            if (entity != null)
            {
                _context.Consulta.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
