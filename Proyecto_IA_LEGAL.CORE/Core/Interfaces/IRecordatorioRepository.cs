using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface IRecordatorioRepository
    {
        Task<IEnumerable<Recordatorio>> GetAllRecordatorioAsync();
        Task<Recordatorio?> GetRecordatorioByIdAsync(long id);
        Task<long> CreateRecordatorioAsync(Recordatorio recordatorio);
        Task<bool> UpdateRecordatorioAsync(Recordatorio recordatorio);
        Task DeleteRecordatorioAsync(long id);
    }
}
