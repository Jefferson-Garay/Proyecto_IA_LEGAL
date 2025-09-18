using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class PlantillaRepository: IPlantillaRepository
    {
        private readonly LegalAiContext _context;

        public PlantillaRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Plantilla>> GetAllPlantillaAsync()
        {
            return await _context.Plantilla.OrderBy(e => e.IdPlantilla).ToListAsync();
        }

        public async Task<Plantilla?> GetPlantillaByIdAsync(long id)
        {
            return await _context.Plantilla.FirstOrDefaultAsync(e => e.IdPlantilla == id);
        }

        public async Task<long> CreatePlantillaAsync(Plantilla plantilla)
        {
            await _context.Plantilla.AddAsync(plantilla);
            await _context.SaveChangesAsync();
            return plantilla.IdPlantilla;
        }

        public async Task<bool> UpdatePlantillaAsync(Plantilla plantilla)
        {
            var existing = await _context.Plantilla.FindAsync(plantilla.IdPlantilla);
            if (existing != null)
            {
                existing.IdJurisdiccion = plantilla.IdJurisdiccion;
                _context.Plantilla.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeletePlantillaAsync(long id)
        {
            var entity = await _context.Plantilla.FindAsync(id);
            if (entity != null)
            {
                _context.Plantilla.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
