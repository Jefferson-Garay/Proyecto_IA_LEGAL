using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Core.Entities;
using Proyecto_IA_LEGAL.CORE.Core.Interfaces;
using Proyecto_IA_LEGAL.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Repositories
{
    public class RecordatorioRepository: IRecordatorioRepository
    {
        private readonly LegalAiContext _context;

        public RecordatorioRepository(LegalAiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Recordatorio>> GetAllRecordatorioAsync()
        {
            return await _context.Recordatorio.OrderBy(e => e.IdRecordatorio).ToListAsync();
        }

        public async Task<Recordatorio?> GetRecordatorioByIdAsync(long id)
        {
            return await _context.Recordatorio.FirstOrDefaultAsync(e => e.IdRecordatorio == id);
        }

        public async Task<long> CreateRecordatorioAsync(Recordatorio recordatorio)
        {
            await _context.Recordatorio.AddAsync(recordatorio);
            await _context.SaveChangesAsync();
            return recordatorio.IdRecordatorio;
        }

        public async Task<bool> UpdateRecordatorioAsync(Recordatorio recordatorio)
        {
            var existing = await _context.Recordatorio.FindAsync(recordatorio.IdRecordatorio);
            if (existing != null)
            {
                existing.IdCaso = recordatorio.IdCaso;
                _context.Recordatorio.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeleteRecordatorioAsync(long id)
        {
            var entity = await _context.Recordatorio.FindAsync(id);
            if (entity != null)
            {
                _context.Recordatorio.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
