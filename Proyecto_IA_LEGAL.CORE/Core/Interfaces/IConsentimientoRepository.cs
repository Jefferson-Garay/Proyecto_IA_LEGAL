using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface IConsentimientoRepository
    {
        Task<IEnumerable<Consentimiento>> GetAllConsentimientoAsync();
        Task<Consentimiento?> GetConsentimientoByIdAsync(long id);
        Task<long> CreateConsentimientoAsync(Consentimiento consentimiento);
        Task<bool> UpdateConsentimientoAsync(Consentimiento consentimiento);
        Task DeleteConsentimientoAsync(long id);
    }
}
