using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class PreguntaPlantillaRepository: IPreguntaPlantillaRepository
    {
        private readonly LegalAiContext _context;

        public PreguntaPlantillaRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PreguntaPlantilla>> GetAllPreguntaPlantillaAsync()
        {
            return await _context.PreguntaPlantilla.OrderBy(e => e.IdPregunta).ToListAsync();
        }

        public async Task<PreguntaPlantilla?> GetPreguntaPlantillaByIdAsync(long id)
        {
            return await _context.PreguntaPlantilla.FirstOrDefaultAsync(e => e.IdPregunta == id);
        }

        public async Task<long> CreatePreguntaPlantillaAsync(PreguntaPlantilla preguntaPlantilla)
        {
            await _context.PreguntaPlantilla.AddAsync(preguntaPlantilla);
            await _context.SaveChangesAsync();
            return preguntaPlantilla.IdPregunta;
        }

        public async Task<bool> UpdatePreguntaPlantillaAsync(PreguntaPlantilla preguntaPlantilla)
        {
            var existing = await _context.PreguntaPlantilla.FindAsync(preguntaPlantilla.IdPregunta);
            if (existing != null)
            {
                existing.IdPlantilla = preguntaPlantilla.IdPlantilla;
                _context.PreguntaPlantilla.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeletePreguntaPlantillaAsync(long id)
        {
            var entity = await _context.PreguntaPlantilla.FindAsync(id);
            if (entity != null)
            {
                _context.PreguntaPlantilla.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
