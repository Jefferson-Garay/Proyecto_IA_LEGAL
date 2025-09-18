using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface IPlantillaRepository
    {
        Task<IEnumerable<Plantilla>> GetAllPlantillaAsync();
        Task<Plantilla?> GetPlantillaByIdAsync(long id);
        Task<long> CreatePlantillaAsync(Plantilla plantilla);
        Task<bool> UpdatePlantillaAsync(Plantilla plantilla);
        Task DeletePlantillaAsync(long id);
    }
}
