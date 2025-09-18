using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class RespuestaRepository: IRespuestaRepository
    {
        private readonly LegalAiContext _context;

        public RespuestaRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Respuesta>> GetAllRespuestaAsync()
        {
            return await _context.Respuesta.OrderBy(e => e.IdRespuesta).ToListAsync();
        }

        public async Task<Respuesta?> GetRespuestaByIdAsync(long id)
        {
            return await _context.Respuesta.FirstOrDefaultAsync(e => e.IdRespuesta == id);
        }

        public async Task<long> CreateRespuestaAsync(Respuesta respuesta)
        {
            await _context.Respuesta.AddAsync(respuesta);
            await _context.SaveChangesAsync();
            return respuesta.IdRespuesta;
        }

        public async Task<bool> UpdateRespuestaAsync(Respuesta respuesta)
        {
            var existing = await _context.Respuesta.FindAsync(respuesta.IdRespuesta);
            if (existing != null)
            {
                existing.IdConsulta = respuesta.IdConsulta;
                _context.Respuesta.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteRespuestaAsync(long id)
        {
            var entity = await _context.Respuesta.FindAsync(id);
            if (entity != null)
            {
                _context.Respuesta.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
