using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface IContratoRepository
    {
        Task<IEnumerable<Contrato>> GetAllContratoAsync();
        Task<Contrato?> GetContratoByIdAsync(long id);
        Task<long> CreateContratoAsync(Contrato contrato);
        Task<bool> UpdateContratoAsync(Contrato contrato);
        Task DeleteContratoAsync(long id);
    }
}
