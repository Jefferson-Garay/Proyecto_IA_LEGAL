using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface IPreguntaPlantillaRepository
    {
        Task<IEnumerable<PreguntaPlantilla>> GetAllPreguntaPlantillaAsync();
        Task<PreguntaPlantilla?> GetPreguntaPlantillaByIdAsync(long id);
        Task<long> CreatePreguntaPlantillaAsync(PreguntaPlantilla preguntaPlantilla);
        Task<bool> UpdatePreguntaPlantillaAsync(PreguntaPlantilla preguntaPlantilla);
        Task DeletePreguntaPlantillaAsync(long id);
    }
}
