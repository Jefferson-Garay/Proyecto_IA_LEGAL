using Proyecto_IA_LEGAL.CORE.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface IVersionArticuloRepository
    {
        Task<IEnumerable<VersionArticulo>> GetAllVersionArticuloAsync();
        Task<VersionArticulo?> GetVersionArticuloByIdAsync(long id);
        Task<long> CreateVersionArticuloAsync(VersionArticulo versionArticulo);
        Task<bool> UpdateVersionArticuloAsync(VersionArticulo versionArticulo);
        Task DeleteVersionArticuloAsync(long id);
    }
}
