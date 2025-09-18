using Proyecto_IA_LEGAL.CORE.Core.Entities;

namespace Proyecto_IA_LEGAL.CORE.Core.Interfaces
{
    public interface IArticuloRepository
    {
        Task<long> CreateArticuloAsync(Articulo articulo);
        Task DeleteArticuloAsync(long id);
        IEnumerable<Articulo> GetAllArticulos();
        Task<IEnumerable<Articulo>> GetAllArticulosAsync();
        Task<bool> UpdateArticuloAsync(Articulo articulo);
    }
}