using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface IRespuestaRepository
    {
        Task<IEnumerable<Respuesta>> GetAllRespuestaAsync();
        Task<Respuesta?> GetRespuestaByIdAsync(long id);
        Task<long> CreateRespuestaAsync(Respuesta respuesta);
        Task<bool> UpdateRespuestaAsync(Respuesta respuesta);
        Task DeleteRespuestaAsync(long id);
    }
}
