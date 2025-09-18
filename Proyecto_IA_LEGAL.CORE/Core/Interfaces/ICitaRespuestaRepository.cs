using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface ICitaRespuestaRepository
    {
        Task<IEnumerable<CitaRespuesta>> GetAllCitaRespuestaAsync();
        Task<CitaRespuesta?> GetCitaRespuestaByIdAsync(long id);
        Task<long> CreateCitaRespuestaAsync(CitaRespuesta citaRespuesta);
        Task<bool> UpdateCitaRespuestaAsync(CitaRespuesta citaRespuesta);
        Task DeleteCitaRespuestaAsync(long id);
    }
}
