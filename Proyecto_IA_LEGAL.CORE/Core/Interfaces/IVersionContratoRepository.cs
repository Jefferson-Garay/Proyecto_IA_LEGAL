using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface IVersionContratoRepository
    {
        Task<IEnumerable<VersionContrato>> GetAllVersionContratoAsync();
        Task<VersionContrato?> GetVersionContratoByIdAsync(long id);
        Task<long> CreateVersionContratoAsync(VersionContrato versionContrato);
        Task<bool> UpdateVersionContratoAsync(VersionContrato versionContrato);
        Task DeleteVersionContratoAsync(long id);
    }
}
