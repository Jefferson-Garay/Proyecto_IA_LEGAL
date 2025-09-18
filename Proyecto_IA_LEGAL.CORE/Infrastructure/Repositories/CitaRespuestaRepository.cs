using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class CitaRespuestaRepository : ICitaRespuestaRepository
    {
        private readonly LegalAiContext _context;

        public CitaRespuestaRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CitaRespuesta>> GetAllCitaRespuestaAsync()
        {
            return await _context.CitaRespuesta.OrderBy(e => e.IdCita).ToListAsync();
        }

        public async Task<CitaRespuesta?> GetCitaRespuestaByIdAsync(long id)
        {
            return await _context.CitaRespuesta.FirstOrDefaultAsync(e => e.IdCita == id);
        }

        public async Task<long> CreateCitaRespuestaAsync(CitaRespuesta citaRespuesta)
        {
            await _context.CitaRespuesta.AddAsync(citaRespuesta);
            await _context.SaveChangesAsync();
            return citaRespuesta.IdCita;
        }

        public async Task<bool> UpdateCitaRespuestaAsync(CitaRespuesta citaRespuesta)
        {
            var existing = await _context.CitaRespuesta.FindAsync(citaRespuesta.IdCita);
            if (existing != null)
            {
                existing.IdRespuesta = citaRespuesta.IdRespuesta;
                _context.CitaRespuesta.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteCitaRespuestaAsync(long id)
        {
            var entity = await _context.CitaRespuesta.FindAsync(id);
            if (entity != null)
            {
                _context.CitaRespuesta.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
