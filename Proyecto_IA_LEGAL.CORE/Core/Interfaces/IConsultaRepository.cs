using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface IConsultaRepository
    {
        Task<IEnumerable<Consulta>> GetAllConsultaAsync();
        Task<Consulta?> GetConsultaByIdAsync(long id);
        Task<long> CreateConsultaAsync(Consulta consulta);
        Task<bool> UpdateConsultaAsync(Consulta consulta);
        Task DeleteConsultaAsync(long id);
    }
}
